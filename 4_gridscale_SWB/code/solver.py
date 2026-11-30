#!/usr/bin/env python
#coding: utf-8

import os
import sys

import numpy as np
import pandas as pd
from scipy.stats import norm
from tqdm import tqdm

from error_models import load_flux_priors, prior_factors
from helpers import (map_vals_to_grid_nan, save_tif, extract_lowrank,
                     extract_lowrank_v2, avg_V, anomaly_lowrank,
                     truncate_box, build_stack, load_inputs)


box_thresh = 0.10  #truncate S0 where more than 10% falls outside the soil bounds
carry_diag_extra = 1.0  #extra independent variance when carrying S to the next month

def run_fusion(cfg):
    os.chdir(os.path.dirname(os.path.abspath(sys.argv[0])))

    template_file = cfg['template_file']
    output_dir = cfg['output_dir']
    folders = cfg['folders']
    f_prior = cfg['f_prior']

    (U_R, s_R, valid_mask, n_valid, phi, ts, geo, proj, scalars,
     mObsSsw_series, vObsSsw_series, mPriorSsw0, W_Ssw0, Lam_Ssw0,
     D_Ssw0, Smin_soil, Smax_soil, common_dates, anomaly_mean, anomaly_sd) = load_inputs(cfg, carry_diag_extra)

    os.makedirs(output_dir, exist_ok=True)

    series = []
    processed = errors = 0

    for i, date_str in enumerate(tqdm(common_dates, desc='joint data fusion')):
        print(f'\n-- {date_str}  ({i+1}/{len(common_dates)}) --')
        try:
            mPriorP, sPriorP, mPriorE, sPriorE, kP, kE, mPriorQirr, sPriorQirr, mPriorQrain, sPriorQrain, mPriorC = \
                load_flux_priors(date_str, folders, valid_mask, ts, template_file)

            mObsSsw = mObsSsw_series[date_str]
            vObsSsw = vObsSsw_series[date_str]

            #refer to Eqs. 7-9 in the manuscript
            mPriorF, W_F, Lam_F = f_prior(n_valid)
            D_F = np.zeros(n_valid, dtype=np.float64)
            D_tot = D_Ssw0 + D_F
            cF = W_F.T @ phi
            vF_basin = float(cF @ (Lam_F * cF))

            #basin-scale (co)variances of P, E and C
            sc = scalars.loc[date_str]
            v_P, v_E, v_C = float(sc.vP), float(sc.vE), float(sc.vC)
            v_PE, v_PC, v_EC = float(sc.vPE), float(sc.vPC), float(sc.vEC)
            dvP = float(sc.vPriorP) - v_P
            dvE = float(sc.vPriorE) - v_E

            #canal weights
            Ibar = float(phi @ mPriorC)
            w_C = mPriorC / Ibar if Ibar > 0 else np.zeros_like(mPriorC)
            sCv = np.sqrt(max(v_C, 0.0)) * w_C

            #refer to Eqs. 2 and 16 in the manuscript
            W_P, Lam_P = prior_factors(sPriorP, float(sc.vPriorP), dvP, U_R, s_R, phi)
            W_E, Lam_E = prior_factors(sPriorE, float(sc.vPriorE), dvE, U_R, s_R, phi)

            #gain scaling from the P, E and C cross-covariances
            gam_P = 1.0 - v_PE / v_P + v_PC / v_P
            gam_E = 1.0 - v_PE / v_E - v_EC / v_E
            gam_C = 1.0 + v_PC / v_C - v_EC / v_C

            #basin storage at the start of the month
            mPriorSsw0_basin_t = float(phi @ mPriorSsw0)
            cSsw0 = W_Ssw0.T @ phi
            vPriorSsw0_basin_t = float(cSsw0 @ (Lam_Ssw0 * cSsw0) + np.sum(phi ** 2 * D_Ssw0))

            #refer to Eqs. S22-S25 in the Supplementary Material
            m_y_prior = mPriorP - mPriorE - mPriorQirr - mPriorQrain + mPriorC + mPriorF
            v_dS = (v_P + v_E + v_C - 2.0 * v_PE + 2.0 * v_PC - 2.0 * v_EC
                    + float(phi @ sPriorQirr) ** 2 + float(phi @ sPriorQrain) ** 2 + vF_basin)
            v_pred = vPriorSsw0_basin_t + v_dS
            v_denom = v_pred + vObsSsw
            innov = mObsSsw - mPriorSsw0_basin_t - float(phi @ m_y_prior)

            #refer to Eqs. S26-S28 in the Supplementary Material
            mPostP, U_P, lam_P, vPostP, gP = kalman_update(
                mPriorP, W_P, Lam_P, +1.0, innov, v_denom, phi,
                gain_scale=gam_P)

            mPostE, U_E, lam_E, vPostE, gE = kalman_update(
                mPriorE, W_E, Lam_E, -1.0, innov, v_denom, phi,
                gain_scale=gam_E)

            #Q_irr is not updated (kept at its prior)
            mPostQirr = mPriorQirr
            W_Qirr = sPriorQirr[:, None].astype(np.float64)
            vPostQirr = (sPriorQirr ** 2).astype(np.float32)
            gQirr = np.zeros(n_valid, dtype=np.float64)

            W_Qrain = sPriorQrain[:, None].astype(np.float64)
            mPostQrain, U_Qrain, lam_Qrain, vPostQrain, gQrain = kalman_update(
                mPriorQrain, W_Qrain, np.ones(1), -1.0, innov, v_denom, phi)

            W_C = sCv[:, None].astype(np.float64)
            mPostC, U_C, lam_C, vPostC, gC = kalman_update(
                mPriorC, W_C, np.ones(1), +1.0, innov, v_denom, phi,
                gain_scale=gam_C)

            mPostF, U_F, lam_F, vPostF, gF = kalman_update(
                mPriorF, W_F, Lam_F, +1.0, innov, v_denom, phi)
            vPostF = (vPostF + D_F).astype(np.float32)

            mPostSsw0, U_Ssw0, lam_Ssw0, vPostSsw0, gSsw0 = kalman_update(
                mPriorSsw0, W_Ssw0, Lam_Ssw0, +1.0, innov, v_denom, phi)
            vPostSsw0 = (vPostSsw0 + D_Ssw0).astype(np.float32)

            #refer to Eqs. S29-S30 in the Supplementary Material
            dS_mean = (mPostP - mPostE - mPostQirr - mPostQrain
                      + mPostC + mPostF)

            phi_Vy_eff = (gP + gE + gQirr + gQrain + gC + gF).astype(np.float32)

            Ssw_mean = mPostSsw0 + dS_mean

            #refer to Eq. S21 in the Supplementary Material
            W_wide, M_wide = build_stack(
                [W_Ssw0, W_P, W_E, W_Qirr, W_Qrain, W_C, W_F],
                [Lam_Ssw0, Lam_P, Lam_E, np.ones(1), np.ones(1), np.ones(1), Lam_F],
                kP, kE, w_C, v_PE, v_PC, v_EC)
            U_prior, Lam_prior = extract_lowrank_v2(W_wide, M_wide)

            W_Rp, M_Rp = build_stack(
                [W_Ssw0, W_P, W_E, W_Qirr, W_Qrain, W_C],
                [Lam_Ssw0, Lam_P, Lam_E, np.ones(1), np.ones(1), np.ones(1)],
                kP, kE, w_C, v_PE, v_PC, v_EC)

            phi_Vy_S_eff = (phi_Vy_eff + gSsw0).astype(np.float32)
            c_S = U_prior.T @ phi_Vy_S_eff
            M_post = np.diag(Lam_prior) - np.outer(c_S, c_S) / v_denom
            U_post, Lam_post = extract_lowrank(U_prior, M_post)

            D_Ssw0_pri = D_Ssw0
            Ssw_mean_raw = Ssw_mean

            #refer to Eqs. 12-15 in the manuscript and Eqs. S31-S33 in the Supplementary Material
            s_anomaly = np.asarray(anomaly_sd[date_str], dtype=np.float64)
            mu_anomaly = np.asarray(anomaly_mean[date_str], dtype=np.float64)
            assert bool(np.all(D_tot > 0.0)), 'V_S is not full rank this month (D_tot <= 0 somewhere)'
            mPostSsw, v0_anomaly, W_vb, M_vb = anomaly_lowrank(
                Ssw_mean_raw.astype(np.float64) - mu_anomaly, D_tot,
                U_post, Lam_post, (s_anomaly ** 2).astype(np.float64))
            mPostSsw = mPostSsw + mu_anomaly
            mPostSsw = mPostSsw - float(np.mean(mPostSsw - Ssw_mean_raw))
            delta_anomaly = mPostSsw - Ssw_mean_raw
            lr_diag = np.einsum('ij,jk,ik->i', W_vb, M_vb, W_vb)
            vPostSsw = np.maximum(v0_anomaly + lr_diag, 1e-6).astype(np.float32)
            Sigma_S_fac = (v0_anomaly, W_vb, M_vb)

            #carry storage to the next month
            mPriorSsw0 = mPostSsw
            _v_carry = np.maximum(vPostSsw, 0.0).astype(np.float64)
            W_Ssw0 = np.sqrt(_v_carry)[:, None]
            Lam_Ssw0 = np.ones(1, dtype=np.float64)
            D_Ssw0 = carry_diag_extra * _v_carry

            gS_vec = phi_Vy_S_eff.astype(np.float64)

            variables = [('S0', mPostSsw0, vPostSsw0, +1.0),
                       ('P', mPostP, vPostP, +1.0),
                       ('E', mPostE, vPostE, -1.0),
                       ('Qirr', mPostQirr, vPostQirr, -1.0),
                       ('Qrain', mPostQrain, vPostQrain, -1.0),
                       ('C', mPostC, vPostC, +1.0),
                       ('F', mPostF, vPostF, +1.0)]

            sm_mean, sm_var, sign_of = {}, {}, {}
            #refer to Eqs. S34-S35 in the Supplementary Material
            G_R = (gS_vec - gF).astype(np.float64)
            W_Rf = np.hstack([W_Rp, G_R[:, None]])
            M_Rf = np.zeros((M_Rp.shape[0] + 1,) * 2)
            M_Rf[:-1, :-1] = M_Rp
            M_Rf[-1, -1] = -1.0 / v_denom
            diag_R = D_Ssw0_pri + np.einsum('ij,jk,ik->i', W_Rf, M_Rf, W_Rf)
            diag_S = Sigma_S_fac[0] + np.einsum(
                'ij,jk,ik->i', Sigma_S_fac[1], Sigma_S_fac[2], Sigma_S_fac[1])
            varF_post = np.maximum(diag_R + diag_S, 1e-6)
            for name, m_post, v_k_own, sign in variables:
                sign_of[name] = sign
                sm_mean[name] = np.array(m_post, dtype=np.float64)
                sm_var[name] = np.asarray(v_k_own, dtype=np.float64)
            sm_mean['F'] = mPostF + delta_anomaly
            sm_var['F'] = varF_post

            #keep S0 within the soil bounds
            s0_box_fix(sm_mean, sm_var, Smin_soil, Smax_soil, phi)

            Ssw_recombined = np.zeros(n_valid)
            for name, *_ in variables:
                Ssw_recombined = Ssw_recombined + sign_of[name] * sm_mean[name]

            #write maps
            for tag, m_arr, v_arr in ([('S', Ssw_recombined, vPostSsw)]
                    + [(nm, sm_mean[nm], sm_var[nm]) for nm, *_ in variables]):
                d = os.path.join(output_dir, f'{tag}_smoothed_tif')
                os.makedirs(d, exist_ok=True)
                save_tif(os.path.join(d, f'm{tag}smoothed_{date_str}.tif'),
                         map_vals_to_grid_nan(np.asarray(m_arr).astype(np.float32),
                                              valid_mask, ts), geo, proj)
                save_tif(os.path.join(d, f's{tag}smoothed_{date_str}.tif'),
                         map_vals_to_grid_nan(np.sqrt(np.maximum(v_arr, 0.0)).astype(np.float32),
                                              valid_mask, ts), geo, proj)

            #check that the soil water balance closes
            closure = float(np.max(np.abs(Ssw_recombined - mPostSsw)))
            print(f'closure {closure:.2e} mm')
            #basin averages for the summary table
            _plus = {'S0': (U_Ssw0, lam_Ssw0), 'P': (U_P, lam_P),
                     'E': (U_E, lam_E), 'Qrain': (U_Qrain, lam_Qrain),
                     'C': (U_C, lam_C)}
            sm_basin_var = {}
            for nm, *_ in variables:
                if nm == 'F':
                    sm_basin_var[nm] = (
                        avg_V(phi, D=D_Ssw0_pri, W=W_Rf, M=M_Rf)
                        + avg_V(phi, D=Sigma_S_fac[0],
                                            W=Sigma_S_fac[1], M=Sigma_S_fac[2]))
                    continue
                if nm == 'Qirr':
                    sm_basin_var[nm] = float((phi @ sPriorQirr) ** 2)
                    continue
                U_k, s_k = _plus[nm]
                sm_basin_var[nm] = avg_V(
                    phi, U=U_k, s=s_k, D=(D_Ssw0_pri if nm == 'S0' else None))
            sm_basin_std_marg = {nm: float(np.sqrt(v))
                                 for nm, v in sm_basin_var.items()}

            def bm(v):
                return float(phi @ v)

            row = {'date': date_str,
                   'mObsSsw': mObsSsw,
                   'mPostSsw': bm(mPostSsw),
                   'sPostSsw': float(np.sqrt(max(
                       np.sum(phi ** 2 * Sigma_S_fac[0])
                       + (Sigma_S_fac[1].T @ phi) @ (Sigma_S_fac[2]
                         @ (Sigma_S_fac[1].T @ phi)), 0.0)))}
            for nm, *_ in variables:
                col = 'Ssw0' if nm == 'S0' else nm
                row[f'mPost{col}'] = float(phi @ sm_mean[nm])
                row[f'sPost{col}'] = sm_basin_std_marg[nm]
            series.append(row)
            processed += 1

        except Exception as exc:
            import traceback
            print(f'error: {exc}')
            traceback.print_exc()
            errors += 1

    if series:
        #write basin summary
        pd.DataFrame(series).to_csv(
            os.path.join(output_dir, 'basin_summary_joint.csv'), index=False)

    print(f'\ndone  processed={processed}  errors={errors}')


#Kalman update of one variable in low-rank form
def kalman_update(m_prior, W_k, Lam_k, sign_k, innov, v_denom, phi,
                      gain_scale=1.0):
    c_k = W_k.T @ phi
    g_k = gain_scale * (W_k @ (Lam_k * c_k))

    m_post = (m_prior + sign_k * g_k * innov / v_denom).astype(np.float64)

    M_k_post = np.diag(Lam_k) - gain_scale ** 2 * \
        np.outer(Lam_k * c_k, Lam_k * c_k) / v_denom
    U_post, s_post = extract_lowrank(W_k, M_k_post)
    diag_V = np.sum((U_post ** 2) * s_post, axis=1).astype(np.float32)

    return (m_post.astype(np.float32),
            U_post.astype(np.float32), s_post.astype(np.float32),
            diag_V, g_k.astype(np.float32))


def s0_box_fix(sm_mean, sm_var, Smin_soil, Smax_soil, phi):
    sd0 = np.sqrt(np.maximum(sm_var['S0'], 1e-12))
    p_out = (norm.cdf((Smin_soil - sm_mean['S0']) / sd0)
             + 1.0 - norm.cdf((Smax_soil - sm_mean['S0']) / sd0))
    fix = p_out > box_thresh
    n_fix = int(fix.sum())
    if n_fix > 0:
        m_tr, v_tr = truncate_box(sm_mean['S0'][fix], sm_var['S0'][fix],
                                  Smin_soil[fix], Smax_soil[fix])
        d0 = m_tr - sm_mean['S0'][fix]
        sm_mean['S0'][fix] = m_tr
        sm_var['S0'][fix] = v_tr
        sm_mean['F'][fix] = sm_mean['F'][fix] - d0
        print(f'S0 bounds: {n_fix} cells, max shift {float(np.max(np.abs(d0))):.1f} mm')
