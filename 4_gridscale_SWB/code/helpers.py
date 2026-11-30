#!/usr/bin/env python
#coding: utf-8
import os
import warnings
from glob import glob

import numpy as np
import pandas as pd
import rioxarray
from osgeo import gdal
from scipy.stats import truncnorm

warnings.filterwarnings('ignore')

try:
    from pyproj import datadir as _pyproj_datadir
    os.environ['PROJ_LIB'] = _pyproj_datadir.get_data_dir()
except Exception:
    pass


def map_vals_to_grid_nan(vals, valid_mask, template_shape):
    grid_flat = np.full(len(valid_mask), np.nan, dtype=np.float32)
    grid_flat[valid_mask] = vals
    return grid_flat.reshape(template_shape)


def save_tif(filepath, data, geo, proj):
    nrows, ncols = data.shape
    driver = gdal.GetDriverByName('GTiff')
    ds = driver.Create(filepath, ncols, nrows, 1, gdal.GDT_Float32)
    ds.SetGeoTransform(geo)
    ds.SetProjection(proj)
    b = ds.GetRasterBand(1)
    b.WriteArray(data.astype(np.float32))
    b.SetNoDataValue(float('nan'))
    ds.FlushCache()
    ds = None


def load_tif_vals(filepath, valid_mask):
    with rioxarray.open_rasterio(filepath) as rds:
        return rds.squeeze().values.astype(np.float32).flatten()[valid_mask]


def load_tif_vals_match(filepath, valid_mask, template_shape, template_file):
    with rioxarray.open_rasterio(filepath) as rds:
        if rds.squeeze().values.shape == template_shape:
            return rds.squeeze().values.astype(np.float32).flatten()[valid_mask]
        with rioxarray.open_rasterio(template_file) as tpl:
            reprojected = rds.rio.reproject_match(tpl)
    return reprojected.squeeze().values.astype(np.float32).flatten()[valid_mask]


def try_load_tif_match(filepath, valid_mask, template_shape, template_file):
    try:
        return load_tif_vals_match(filepath, valid_mask, template_shape, template_file)
    except Exception:
        return np.zeros(int(valid_mask.sum()), dtype=np.float32)


def q_date(d):
    y, m, dd = d.split('.')
    return f'{dd}.{m}.{y}'


def load_inputs(cfg, carry_diag_extra):
    template_file = cfg['template_file']
    folders = cfg['folders']
    R_factors = np.load(cfg['lowrank_npz'])
    U_R, s_R, valid_mask = (R_factors['U'].astype(np.float64),
                            R_factors['s'].astype(np.float64),
                            R_factors['valid_mask'])
    n_valid = int(valid_mask.sum())
    phi = np.ones(n_valid, dtype=np.float64) / n_valid

    tds = gdal.Open(template_file)
    ts = tds.ReadAsArray().astype(np.float32).shape
    geo, proj = tds.GetGeoTransform(), tds.GetProjection()

    scalars = pd.read_csv(cfg['scalars_csv']).set_index('date')

    #refer to Eqs. 10-11 in the manuscript
    df_smap = pd.read_excel(cfg['srz_obs_xlsx'])
    df_smap['date'] = pd.to_datetime(df_smap['date']).dt.strftime('%Y.%m.%d')
    mObsSsw_series = dict(zip(df_smap['date'], df_smap['mSrzObs']))
    vObsSsw_series = dict(zip(df_smap['date'], df_smap['sSrzObs'].pow(2)))

    #initial storage S0
    mPriorSsw0 = np.nan_to_num(load_tif_vals_match(
        cfg['s0_mean_tif'], valid_mask, ts, template_file), nan=0.0)
    sPriorSsw0 = np.nan_to_num(np.abs(load_tif_vals_match(
        cfg['s0_std_tif'], valid_mask, ts, template_file)), nan=0.0).astype(np.float64)

    #refer to Eq. 16 in the manuscript
    W_Ssw0 = sPriorSsw0[:, None]
    Lam_Ssw0 = np.ones(1, dtype=np.float64)
    D_Ssw0 = (carry_diag_extra * sPriorSsw0 ** 2).astype(np.float64)


    def load_theta(path):
        v = np.nan_to_num(load_tif_vals_match(path, valid_mask, ts, template_file),
                          nan=0.0).astype(np.float64)
        bad = (v < -1.0) | (v > 2.0)
        return np.where(bad, np.median(v[~bad]), v)

    #soil bounds from the residual and saturated water content (1 m depth)
    theta_res_f = load_theta(cfg['theta_res_tif'])
    theta_sat_f = load_theta(cfg['theta_sat_tif'])
    Rz = 1000.0
    Smin_soil = theta_res_f * Rz
    Smax_soil = theta_sat_f * Rz

    common_dates = sorted([
        os.path.basename(f)[-14:-4]
        for f in glob(os.path.join(folders['emax'], '*.tif'))
    ])
    common_dates = [d for d in common_dates if d in mObsSsw_series]
    max_dates = os.environ.get('max_dates')
    if max_dates:
        common_dates = common_dates[:int(max_dates)]
    print(f'{len(common_dates)} dates  ({common_dates[0]} to {common_dates[-1]})\n')
    #refer to Eqs. 12-15 in the manuscript
    anomaly_mean = dict(np.load(cfg['anomaly_mean_npz']))
    anomaly_sd = dict(np.load(cfg['anomaly_sd_npz']))
    return (U_R, s_R, valid_mask, n_valid, phi, ts, geo, proj, scalars,
            mObsSsw_series, vObsSsw_series, mPriorSsw0, W_Ssw0, Lam_Ssw0,
            D_Ssw0, Smin_soil, Smax_soil, common_dates, anomaly_mean, anomaly_sd)


#back to low-rank form U, s
def extract_lowrank(W, M):
    eigvals, eigvecs = np.linalg.eigh(M)
    tol_e = 1e-12 * max(float(np.abs(eigvals).max()), 1.0)
    pos = eigvals > tol_e
    A = W @ eigvecs[:, pos]
    B = A * np.sqrt(eigvals[pos])

    BtB = 0.5 * (B.T @ B + (B.T @ B).T)
    eta, V = np.linalg.eigh(BtB)
    idx = np.argsort(eta)[::-1]
    eta, V = eta[idx], V[:, idx]

    tol2 = 1e-12 * max(float(eta[0]) if len(eta) > 0 else 1.0, 1.0)
    pos2 = eta > tol2
    s_out = eta[pos2]
    U_out = B @ V[:, pos2] / np.sqrt(s_out)

    return U_out.astype(np.float32), s_out.astype(np.float32)


#same, using a QR decomposition
def extract_lowrank_v2(W, M):
    Q, R = np.linalg.qr(W)
    Mp = R @ M @ R.T
    Mp = 0.5 * (Mp + Mp.T)
    eigvals, eigvecs = np.linalg.eigh(Mp)
    tol = 1e-9 * max(float(np.abs(eigvals).max()), 1.0)
    pos = eigvals > tol
    U_out = Q @ eigvecs[:, pos]
    s_out = eigvals[pos]
    return U_out.astype(np.float64), s_out.astype(np.float64)


#basin-average variance phi' V phi
def avg_V(phi, U=None, s=None, D=None, W=None, M=None):
    v = 0.0
    if D is not None:
        v += float(np.sum(phi ** 2 * D))
    if U is not None and s is not None and U.size:
        c = U.T.astype(np.float64) @ phi
        v += float(np.sum(np.asarray(s, dtype=np.float64) * c ** 2))
    if W is not None and M is not None and W.size:
        c = W.T.astype(np.float64) @ phi
        v += float(c @ np.asarray(M, dtype=np.float64) @ c)
    return max(v, 0.0)


#refer to Eqs. S31-S33 in the Supplementary Material
def anomaly_lowrank(m, D, U, Lam, q):
    n = m.shape[0]
    qi = 1.0 / q
    Di = 1.0 / D
    DiU = Di[:, None] * U
    C = np.linalg.inv(np.diag(1.0 / Lam) + U.T @ DiU)

    r = U.shape[1]
    W_p = np.hstack([DiU, np.ones((n, 1)), qi[:, None]])
    M_p = np.zeros((r + 2, r + 2))
    M_p[:r, :r] = -C
    M_p[r, r] = qi.sum() / n ** 2
    M_p[r, r + 1] = M_p[r + 1, r] = -1.0 / n

    p0 = Di + qi
    ip0 = 1.0 / p0
    W_v = ip0[:, None] * W_p
    B = W_p.T @ W_v
    M_v = -np.linalg.solve(np.eye(r + 2) + M_p @ B, M_p)
    M_v = 0.5 * (M_v + M_v.T)

    t = m - m.mean()
    t = t * qi
    t = t - t.mean()
    m_post = m - (ip0 * t + W_v @ (M_v @ (W_v.T @ t)))
    return m_post, ip0, W_v, M_v


#refer to Eq. S21 in the Supplementary Material
def build_stack(blocks, lams, kP, kE, w_C, v_PE, v_PC, v_EC):
    W = np.hstack(blocks + [kP[:, None], kE[:, None], w_C[:, None]])
    sizes = [blk.shape[1] for blk in blocks] + [1, 1, 1]
    off = np.cumsum([0] + sizes)
    M = np.zeros((off[-1], off[-1]))
    for i, lam in enumerate(lams):
        M[off[i]:off[i + 1], off[i]:off[i + 1]] = np.diag(lam)
    i_kP, i_kE, i_wC = off[len(blocks)], off[len(blocks) + 1], off[len(blocks) + 2]
    M[i_kP, i_kE] = M[i_kE, i_kP] = -v_PE
    M[i_kP, i_wC] = M[i_wC, i_kP] = +v_PC
    M[i_kE, i_wC] = M[i_wC, i_kE] = -v_EC
    return W, M


#mean and variance of a truncated normal
def truncate_box(m, v, lo, hi):
    sd = np.sqrt(np.maximum(v, 1e-12))
    a = (lo - m) / sd
    b = (hi - m) / sd
    m_tr = truncnorm.mean(a, b, loc=m, scale=sd)
    v_tr = truncnorm.var(a, b, loc=m, scale=sd)
    return m_tr.astype(np.float64), np.maximum(v_tr, 1e-12).astype(np.float64)
