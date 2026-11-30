#Usage: python build_seasonalcv_errors.py
from pathlib import Path

import numpy as np
import pandas as pd
import rasterio

here = Path(__file__).parent
out = here.parent / 'output'


#refer to Eq. 15 in the manuscript
def cv(m):
    return 0.15 if m in (7, 8, 9) else 0.30


mu = np.load(out / 'storage_anomaly_mean.npz')
obs = pd.read_excel(out / 'SrzObs_RF.xlsx', parse_dates=['date'])
basin = dict(zip(obs.date.dt.strftime('%Y.%m.%d'), obs.mSrzObs))
res = {}
for k in mu.files:
    S = mu[k].astype(np.float64) + basin[k]
    s = cv(int(k[5:7])) * S
    if not np.all(np.isfinite(s)) or s.min() <= 0:
        raise ValueError(k)
    res[k] = s.astype(np.float32)
np.savez_compressed(out / 'rf_seasonalcv_band_sd.npz', **res)
o = pd.read_excel(out / 'SrzObs_RF.xlsx', parse_dates=['date'])
o['sSrzObs'] = [cv(d.month) * m for d, m in zip(o.date, o.mSrzObs)]
o.to_excel(out / 'SrzObs_RF_seasonalcv.xlsx', index=False)
with rasterio.open(out / 'RF_S0_mean_2002.12.01.tif') as r:
    p = r.profile
    a = r.read(1).astype(np.float64)
#initial storage error, 30% of the storage
sd0 = np.where(np.isfinite(a), 0.30 * a, np.nan).astype(np.float32)
with rasterio.open(out / 'RF_S0_std_seasonalcv_2002.12.01.tif', 'w', **p) as w:
    w.write(sd0, 1)
