#Usage: python build_inputs_productspread.py
from pathlib import Path

import numpy as np
import pandas as pd

here = Path(__file__).parent
inp = here.parent / 'input'
out = here.parent / 'output'


def rd(f):
    return pd.read_excel(f, parse_dates=['date']).set_index('date').mSrzObs


P = pd.DataFrame({'H08': rd(out / 'SrzObs_RF_seasonalcv.xlsx'), 'ESA': rd(inp / 'SrzObs_ESA.xlsx'),
                  'SMOS': rd(inp / 'SrzObs_SMOS.xlsx'),
                  'pyWaPOR': pd.read_csv(inp / 'pywapor_ts.csv', parse_dates=['date']).set_index('date').storage_mm}
                 ).reindex(pd.date_range('2003-01-01', '2022-12-01', freq='MS'))
#refer to Eq. 11 in the manuscript
rel = P.std(axis=1) / P.H08
cB = rel.groupby(rel.index.month).mean()
ct = pd.Series({k: 0.15 if k in (7, 8, 9) else 0.30 for k in range(1, 13)})
#refer to Eq. 15 in the manuscript
cA = np.sqrt(ct ** 2 - cB ** 2)
pd.DataFrame({'c_total': ct, 'c_basin': cB, 'c_anomaly': cA}).round(4).to_csv(out / 'error_fractions_by_month.csv')
assert (cB < ct).all()
o = pd.read_excel(out / 'SrzObs_RF_seasonalcv.xlsx')
mon = pd.to_datetime(o.date).dt.month
o2 = o.copy()
o2['sSrzObs'] = cB.reindex(mon).values * o.mSrzObs.values
o2.to_excel(out / 'SrzObs.xlsx', index=False)
sd = np.load(out / 'rf_seasonalcv_band_sd.npz')
res = {k: (sd[k].astype(np.float64) * cA[int(k[5:7])] / ct[int(k[5:7])]).astype(np.float32) for k in sd.files}
np.savez_compressed(out / 'storage_anomaly_sd.npz', **res)
