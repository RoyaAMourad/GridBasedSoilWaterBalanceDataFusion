#Usage: python build_runoff_priors.py <basin folder>
import sys
from pathlib import Path

import pandas as pd

basin = Path(sys.argv[1])
d = pd.read_csv(basin / 'priors_baseflow.csv', parse_dates=['date']).set_index('date')
r = pd.read_csv(basin / 'Qbf_wflow_monthly.csv', index_col=0, parse_dates=True)['Qbf']
#refer to Table S1 in the Supplementary Material
o = pd.DataFrame(index=d.index)
o['mQrain'] = d.mu_rain
o['sQrain'] = d.sig_rain
clim = r.groupby(r.index.month).mean()
o['mQbf'] = [0.75 * clim[t.month] for t in o.index]
o['sQbf'] = 4.5
o['mQesc'] = d.mu_esc
o['sQesc'] = d.sig_esc
o['sQext'] = d.sig_res
#fixed fluxes: domestic, industrial and irrigation runoff
o['QFix'] = d.mu_dom + d.mu_ind + d.mu_irr
o['vFix'] = d.sig_dom ** 2 + d.sig_ind ** 2
assert o.notna().all().all()
o.to_csv(basin / 'runoff_priors.csv', index=False, float_format='%.6f')
