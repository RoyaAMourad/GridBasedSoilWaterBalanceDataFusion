#Usage: python build_rf_fusion_inputs.py
import glob
from pathlib import Path

import numpy as np
import pandas as pd
import rasterio

here = Path(__file__).parent
inp = here.parent / 'input'
out = here.parent / 'output'
out.mkdir(exist_ok=True)
shared = here.parent.parent / '4_gridscale_SWB' / 'input'

with rasterio.open(shared / 'WaPOR_ETa_2003.01.01.tif') as t:
    prof = t.profile
    tr = t.transform
    shp = (t.height, t.width)
vm = np.load(shared / 'lowrank_factors.npz')['valid_mask'].astype(bool)
rows, cols = np.unravel_index(np.flatnonzero(vm), shp)
plat = tr.f + (rows + 0.5) * tr.e
plon = tr.c + (cols + 0.5) * tr.a
files = sorted(glob.glob(str(inp / 'RF_RZSM' / 'PredictedSM_*.csv')))
cl = np.array([[float(x) for x in Path(f).stem.split('_')[1:3]] for f in files])
d2 = (plat[:, None] - cl[None, :, 0]) ** 2 + (plon[:, None] - cl[None, :, 1]) ** 2
cell = np.argmin(d2, 1)
months = pd.date_range('2002-12-01', '2022-12-01', freq='MS')
V = np.full((len(files), len(months)), np.nan)
for j, f in enumerate(files):
    d = pd.read_csv(f, sep=r'\s+', header=None, names=['y', 'm', 'd', 'sm'])
    d['t'] = pd.to_datetime(dict(year=d.y, month=d.m, day=d.d))
    eom = d.groupby([d.t.dt.year, d.t.dt.month]).last()
    for i, mth in enumerate(months):
        if (mth.year, mth.month) in eom.index:
            V[j, i] = eom.loc[(mth.year, mth.month), 'sm'] * 1000.0
assert np.isfinite(V[np.unique(cell)]).all()
pix = V[cell].T
#refer to Eq. 10 in the manuscript
basin = pix.mean(1)
pd.DataFrame({'date': months[1:], 'mSrzObs': basin[1:]}).to_excel(out / 'SrzObs_RF.xlsx', index=False)
mu = {f'{m:%Y.%m.%d}': (pix[i] - basin[i]).astype(np.float32) for i, m in enumerate(months) if i > 0}
np.savez_compressed(out / 'rf_anomaly_mu.npz', **mu)
g = np.full(vm.size, np.nan, np.float32)
g[vm] = pix[0]
p2 = dict(prof)
p2.update(dtype='float32', count=1, nodata=np.nan)
with rasterio.open(out / 'RF_S0_mean_2002.12.01.tif', 'w', **p2) as o:
    o.write(g.reshape(shp), 1)
