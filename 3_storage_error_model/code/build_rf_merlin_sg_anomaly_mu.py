#Usage: python build_rf_merlin_sg_anomaly_mu.py
import glob
from pathlib import Path

import numpy as np
import pandas as pd
import rasterio
from rasterio.warp import reproject, Resampling

here = Path(__file__).parent
inp = here.parent / 'input'
out = here.parent / 'output'
shared = here.parent.parent / '4_gridscale_SWB' / 'input'

with rasterio.open(shared / 'WaPOR_ETa_2003.01.01.tif') as t:
    tr, crs, shp = t.transform, t.crs, (t.height, t.width)
vm = np.load(shared / 'lowrank_factors.npz')['valid_mask'].astype(bool)


def rd(p):
    with rasterio.open(p) as f:
        a = f.read(1).astype(np.float64)
    a[(a < -9000) | ~np.isfinite(a)] = np.nan
    return a.ravel()[vm]


def warp(p):
    with rasterio.open(p) as f:
        src = f.read(1).astype(np.float64)
        src[(src <= 0) | ~np.isfinite(src)] = np.nan
        o = np.full(shp, np.nan)
        reproject(src, o, src_transform=f.transform, src_crs=f.crs or crs, dst_transform=tr, dst_crs=crs,
                  resampling=Resampling.bilinear, src_nodata=np.nan, dst_nodata=np.nan)
    return o.ravel()[vm]


SG = inp / 'SoilGrids2_0_100cm'
LAY = [('0-5cm', 5), ('5-15cm', 10), ('15-30cm', 15), ('30-60cm', 30), ('60-100cm', 40)]
Sfc_px = sum(th * warp(SG / f'wv0033_{d}_mean.tif') for d, th in LAY) * 10 * 1e-3
Swp_px = sum(th * warp(SG / f'wv1500_{d}_mean.tif') for d, th in LAY) * 10 * 1e-3
for a in (Sfc_px, Swp_px):
    a[np.isnan(a)] = np.nanmedian(a)
Smin = 1000 * rd(shared / 'theta_res.tif')
Smin[np.isnan(Smin)] = np.nanmedian(Smin)
rows, cols = np.unravel_index(np.flatnonzero(vm), shp)
plat = tr.f + (rows + 0.5) * tr.e
plon = tr.c + (cols + 0.5) * tr.a
files = sorted(glob.glob(str(inp / 'RF_RZSM' / 'PredictedSM_*.csv')))
cl = np.array([[float(x) for x in Path(f).stem.split('_')[1:3]] for f in files])
cell = np.argmin((plat[:, None] - cl[None, :, 0]) ** 2 + (plon[:, None] - cl[None, :, 1]) ** 2, 1)
Sfc = pd.Series(Sfc_px).groupby(cell).transform('mean').values
Swp = pd.Series(Swp_px).groupby(cell).transform('mean').values
mu = np.load(out / 'rf_anomaly_mu.npz')
obs = pd.read_excel(out / 'SrzObs_RF.xlsx', parse_dates=['date']).set_index('date')


def within(x):
    return x - pd.Series(x).groupby(cell).transform('mean').values


res = {}
for d in pd.date_range('2003-01-01', periods=240, freq='MS'):
    k = f'{d:%Y.%m.%d}'
    E = rd(inp / 'E_grid' / f'mPostE_{k}.tif')
    ET0 = rd(inp / 'ETref' / f'ETref_ERA5_{k}.tif')
    r = np.clip(E / ET0, 0, 1)
    r[np.isnan(r)] = np.nanmedian(r)
    #refer to Eq. 14 in the manuscript
    dlt = (Sfc - Swp) * within(r)
    RF = mu[k] + obs.mSrzObs.loc[d]
    V = np.clip(RF + dlt, Smin, np.maximum(Sfc, RF))
    #refer to Eq. 13 in the manuscript
    res[k] = (V - obs.mSrzObs.loc[d]).astype(np.float32)
np.savez_compressed(out / 'storage_anomaly_mean.npz', **res)
