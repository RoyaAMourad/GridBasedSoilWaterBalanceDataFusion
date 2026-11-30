#Usage: python build_monthly_canal_irrigation.py
import os
import re
import sys

import numpy as np
import pandas as pd
import rasterio
from rasterio.warp import reproject, Resampling

os.chdir(os.path.dirname(os.path.abspath(sys.argv[0])))
TEMPLATE = '../../4_gridscale_SWB/input/WaPOR_ETa_2003.01.01.tif'
RESULTS_I = '../input/basin_posteriors/resultsI.out'
TS_IN = '../input/canal_fraction'
CROP_DIR = '../input/cropland_fraction'
MONTHLY = '../output/C'
os.makedirs(MONTHLY, exist_ok=True)
CROP_YEARS = [2015, 2016, 2017, 2018, 2019]
NODATA = -9999.0

with rasterio.open(TEMPLATE) as s:
    tpl = s.read(1).astype('f4')
    TR, CRS = s.transform, s.crs
    H, W = s.height, s.width
    tnd = s.nodata
    PROF = s.profile.copy()
BASIN = (tpl != tnd) & np.isfinite(tpl)


def parse_means(path):
    out = []
    with open(path) as f:
        for line in f:
            m = re.match(r'Gaussian\(([\d.eE+\-]+),\s*([\d.eE+\-]+)\)', line.strip())
            if m:
                out.append(float(m.group(1)))
    return np.array(out)


_crop = {}


def cropland(year):
    sy = min(CROP_YEARS, key=lambda y: abs(y - year))  #nearest GLC100 year
    if sy not in _crop:
        with rasterio.open(os.path.join(CROP_DIR, f'crops_frac_{sy}.tif')) as s:
            a = s.read(1).astype('f4')
            a[a == s.nodata] = np.nan
            st, sc = s.transform, (s.crs or CRS)
        d = np.full((H, W), np.nan, 'f4')
        reproject(a, d, src_transform=st, src_crs=sc, dst_transform=TR, dst_crs=CRS,
                  resampling=Resampling.average, src_nodata=np.nan, dst_nodata=np.nan)
        d[~BASIN] = np.nan
        _crop[sy] = d
    return _crop[sy]


def write_tif(arr, path):
    out = arr.copy()
    out[~np.isfinite(out)] = NODATA
    p = PROF.copy()
    p.update(dtype='float32', count=1, nodata=NODATA, compress='lzw')
    with rasterio.open(path, 'w', **p) as d:
        d.write(out.astype('float32'), 1)


I_mean = parse_means(RESULTS_I)
DATES = pd.date_range('2003-01-01', periods=len(I_mean), freq='MS')
weight = {}
for year in sorted(set(DATES.year)):
    with rasterio.open(os.path.join(TS_IN, f'canal_fraction_{year}.tif')) as s:
        cf = s.read(1).astype('f4')
        cf[cf == s.nodata] = np.nan
    w = cf * cropland(year)
    #refer to Eq. 3 in the manuscript
    w = w / np.nanmean(w[BASIN])
    w[~BASIN] = np.nan
    weight[year] = w
for i, dt in enumerate(DATES):
    write_tif(I_mean[i] * weight[dt.year], os.path.join(MONTHLY, f'canal_irr_{dt.year}.{dt.month:02d}.tif'))
