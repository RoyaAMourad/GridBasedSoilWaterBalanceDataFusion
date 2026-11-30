#!/usr/bin/env python
#coding: utf-8

import os
import numpy as np
from helpers import load_tif_vals, load_tif_vals_match, try_load_tif_match, q_date


#refer to Eqs. 2-5 in the manuscript and Eqs. S17-S20 in the Supplementary Material
def load_flux_priors(date_str, folders, valid_mask, ts, template_file):
    qd = q_date(date_str)
    lm = lambda p: load_tif_vals_match(p, valid_mask, ts, template_file)
    tm = lambda p: try_load_tif_match(p, valid_mask, ts, template_file)

    mPriorP = np.nan_to_num(lm(os.path.join(folders['mpostp'], f'mPostP_{date_str}.tif')), nan=0.0).astype(np.float64)
    sPriorP = np.nan_to_num(np.abs(lm(os.path.join(folders['spriorp'], f'sPriorP_{date_str}.tif'))), nan=0.0).astype(np.float64)
    mPriorE = np.nan_to_num(lm(os.path.join(folders['mposte'], f'mPostE_{date_str}.tif')), nan=0.0).astype(np.float64)
    sPriorE = np.nan_to_num(np.abs(lm(os.path.join(folders['spriore'], f'sPriorE_{date_str}.tif'))), nan=0.0).astype(np.float64)
    kP = np.nan_to_num(lm(os.path.join(folders['kp'], f'KP_{date_str}.tif')), nan=0.0).astype(np.float64)
    kE = np.nan_to_num(lm(os.path.join(folders['ke'], f'KE_{date_str}.tif')), nan=0.0).astype(np.float64)
    mPriorQirr = np.maximum(np.nan_to_num(lm(os.path.join(folders['qirr'], f'mPostQirr_{qd}.tif')), nan=0.0), 0.0).astype(np.float64)
    sPriorQirr = np.nan_to_num(np.abs(tm(os.path.join(folders['sqirr'], f'sPostQirr_{qd}.tif'))), nan=0.0).astype(np.float64)
    mPriorQrain = np.nan_to_num(lm(os.path.join(folders['qrain'], f'mPostQrain_{qd}.tif')), nan=0.0).astype(np.float64)
    sPriorQrain = np.nan_to_num(np.abs(tm(os.path.join(folders['sqrain'], f'sPostQrain_{qd}.tif'))), nan=0.0).astype(np.float64)
    mPriorC = np.nan_to_num(load_tif_vals(
        os.path.join(folders['c'], f'canal_irr_{date_str[:7]}.tif'), valid_mask), nan=0.0).astype(np.float64)
    return mPriorP, sPriorP, mPriorE, sPriorE, kP, kE, mPriorQirr, sPriorQirr, mPriorQrain, sPriorQrain, mPriorC


#refer to Eq. 16 in the manuscript
def prior_factors(sDiag, vPrior, dv, U_R, s_R, phi):
    W0 = sDiag[:, None] * U_R
    if vPrior <= 0.0:
        return W0, s_R.copy()
    a = s_R * (W0.T @ phi) / vPrior
    M0 = np.diag(s_R) - dv * np.outer(a, a)
    lam, Q = np.linalg.eigh(M0)
    keep = lam > 1e-14 * max(float(lam.max()), 1.0)
    return (W0 @ Q[:, keep]).astype(np.float64), lam[keep].astype(np.float64)


sPriorF = 500.0  #mm/month
#refer to Eqs. 7-9 in the manuscript
def f_prior(n_valid):
    mPriorF = np.zeros(n_valid, dtype=np.float64)
    W_F = np.full((n_valid, 1), sPriorF, dtype=np.float64)
    Lam_F = np.ones(1, dtype=np.float64)
    return mPriorF, W_F, Lam_F
