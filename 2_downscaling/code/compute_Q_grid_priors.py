#Usage: python compute_Q_grid_priors.py
import re
import numpy as np
import pandas as pd
import rasterio
from rasterio.warp import reproject, Resampling
from pathlib import Path


here = Path(__file__).parent
inp  = here.parent / 'input'
outd = here.parent / 'output'
outd.mkdir(exist_ok=True)

#basin Q_rain posterior from the total water balance run
gauss_re = re.compile(r'Gaussian\(\s*([\d.eE+\-]+),\s*([\d.eE+\-]+)\)')
post_means, post_vars = [], []
with open(inp / 'basin_posteriors' / 'resultsQrain.out') as fh:
    for line in fh:
        m = gauss_re.search(line)
        if m:
            post_means.append(float(m.group(1)))
            post_vars.append(float(m.group(2)))
dates = pd.date_range('2003-01-01', periods=len(post_means), freq='MS')

mu_irr  = 0.0
sig_irr = 5.0  #mm/month


cv_rain = 0.50
cv_rain_tight = 0.10
builtup_class = 50
hill_elevation = 350.0  #m
gcn_dir = inp / 'GCN250_Galeta_masked'
crop_dir = inp / 'cropland_fraction'

dirs = {
    'mPostQrain': outd / 'mPostQrain',
    'sPostQrain': outd / 'sPostQrain',
    'mPostQirr':  outd / 'mPostQirr',
    'sPostQirr':  outd / 'sPostQirr',
}
for d in dirs.values():
    d.mkdir(exist_ok=True)

#refer to Eqs. S17-S20 in the Supplementary Material
def kalman_update(m_prior, s_diag, mu_post, v_post, valid):
    s_bar = float(np.nanmean(s_diag[valid]))
    v_basin_prior = s_bar ** 2
    if s_bar == 0 or v_basin_prior == 0:
        m_out = np.where(valid, mu_post, np.nan).astype(np.float32)
        s_out = np.where(valid, np.sqrt(v_post), np.nan).astype(np.float32)
        return m_out, s_out
    K = np.where(valid, s_diag / s_bar, 0.0)
    innov = mu_post - float(np.nanmean(m_prior[valid]))
    m_out = np.where(valid, m_prior + K * innov, np.nan)
    v_out = np.where(valid, s_diag ** 2 * v_post / v_basin_prior, np.nan)
    s_out = np.sqrt(np.where(valid, v_out, np.nan))
    return m_out.astype(np.float32), s_out.astype(np.float32)

#move negative Q_rain to the other cells, keeping the basin total
def nonneg_closed(m, s_diag, valid, it_max=100):
    m = m.astype(np.float64).copy()
    free = valid & (s_diag > 0)
    it = 0
    while it < it_max:
        neg = valid & (m < 0)
        if not neg.any():
            break
        deficit = -m[neg].sum()
        m[neg] = 0.0
        free &= ~neg
        w = s_diag[free]
        m[free] -= deficit * w / w.sum()
        it += 1
    return m

with rasterio.open(gcn_dir / f'Q_01.01.{dates[0].year}.tif') as src:
    tr, crs, sh = src.transform, src.crs, src.shape
with rasterio.open(inp / 'Land_Cover_Copernicus_2015.tif') as src:
    builtup = np.zeros(sh, 'float32')
    reproject((src.read(1) == builtup_class).astype('float32'), builtup,
              src_transform=src.transform, src_crs=src.crs, dst_transform=tr, dst_crs=crs,
              resampling=Resampling.average)
with rasterio.open(inp / 'HydroSHEDS_DEM_merged_cropped.tif') as src:
    z = src.read(1).astype('float32')
    z[z == src.nodata] = np.nan
    elevation = np.full(sh, np.nan, 'float32')
    reproject(z, elevation, src_transform=src.transform, src_crs=src.crs, dst_transform=tr, dst_crs=crs,
              resampling=Resampling.average, src_nodata=np.nan, dst_nodata=np.nan)
#cells with the smaller error: built-up share and hills
hill = np.nan_to_num(elevation) >= hill_elevation
w_tight = np.where(hill, 1.0, np.clip(builtup, 0.0, 1.0)).astype(np.float64)

for i, date in enumerate(dates):
    yyyy, mm, dd = date.year, f'{date.month:02d}', f'{date.day:02d}'
    tag = f'{dd}.{mm}.{yyyy}'

    if not (gcn_dir / f'Q_{tag}.tif').exists():
        continue

    with rasterio.open(gcn_dir / f'Q_{tag}.tif') as src:
        mPriorQrain = src.read(1).astype(np.float32)
        profile = src.profile.copy()
        nd = src.nodata
        if nd is not None:
            mPriorQrain[mPriorQrain == nd] = np.nan
        dst_transform, dst_crs = src.transform, src.crs
        H, W = src.height, src.width
    profile.update(dtype='float32', nodata=np.nan, count=1)
    valid_r = ~np.isnan(mPriorQrain)

    c = np.where(valid_r, mPriorQrain, 0.0)
    tot, tt, oth = c[valid_r].sum(), (w_tight * c)[valid_r].sum(), ((1.0 - w_tight) * c)[valid_r].sum()
    f = float(np.clip((tot - tt) / oth, 0.0, 1.0)) if oth > 0 else 1.0
    #refer to Table S3 in the Supplementary Material
    m_rain = c * (w_tight + f * (1.0 - w_tight))
    sPriorQrain = c * (cv_rain_tight * w_tight + cv_rain * f * (1.0 - w_tight))
    mPostQrain, sPostQrain = kalman_update(np.where(valid_r, m_rain, np.nan), sPriorQrain,
                                           post_means[i], post_vars[i], valid_r)
    mPostQrain = np.where(valid_r, nonneg_closed(mPostQrain, sPriorQrain, valid_r), np.nan).astype(np.float32)

    crop_year = min(max(date.year, 2015), 2019)  #GLC100 is available for 2015-2019
    with rasterio.open(crop_dir / f'crops_frac_{crop_year}.tif') as src_c:
        src_c_arr = src_c.read(1).astype(np.float32)
        nd_c = src_c.nodata
        if nd_c is not None:
            src_c_arr[src_c_arr == nd_c] = np.nan
        src_c_crs = src_c.crs if src_c.crs else dst_crs
        src_c_transform = src_c.transform
    fv = np.full((H, W), np.nan, dtype=np.float32)
    reproject(source=src_c_arr, destination=fv,
              src_transform=src_c_transform, src_crs=src_c_crs,
              dst_transform=dst_transform, dst_crs=dst_crs,
              resampling=Resampling.bilinear,
              src_nodata=np.nan, dst_nodata=np.nan)
    fv[~valid_r] = np.nan
    valid_i = ~np.isnan(fv) & (fv > 0)
    fv_mean = float(np.nanmean(fv[valid_i])) if valid_i.any() else 0.0

    if fv_mean > 0:
        pattern = np.where(valid_i, fv / fv_mean, 0.0).astype(np.float32)
        mPriorQirr = np.zeros_like(pattern)
        #refer to Table S3 in the Supplementary Material
        sPriorQirr = sig_irr * pattern
        mPostQirr, sPostQirr = kalman_update(mPriorQirr, sPriorQirr, mu_irr, sig_irr ** 2, valid_i)
    else:
        mPostQirr = np.full_like(mPriorQrain, np.nan)
        sPostQirr = np.full_like(mPriorQrain, np.nan)

    out_files = {
        dirs['mPostQrain'] / f'mPostQrain_{tag}.tif': mPostQrain,
        dirs['sPostQrain'] / f'sPostQrain_{tag}.tif': sPostQrain,
        dirs['mPostQirr']  / f'mPostQirr_{tag}.tif':  mPostQirr,
        dirs['sPostQirr']  / f'sPostQirr_{tag}.tif':  sPostQirr,
    }
    for path, arr in out_files.items():
        with rasterio.open(path, 'w', **profile) as dst:
            dst.write(arr, 1)
