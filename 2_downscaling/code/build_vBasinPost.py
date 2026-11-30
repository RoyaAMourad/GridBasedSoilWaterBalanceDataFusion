#Usage: python build_vBasinPost.py <basin folder> <output folder>
import re
import sys
from pathlib import Path

import numpy as np
import pandas as pd
from scipy.optimize import fsolve

basin, out = Path(sys.argv[1]), Path(sys.argv[2])
out.mkdir(parents=True, exist_ok=True)
G = re.compile(r'Gaussian\(\s*([\d.eE+\-]+),\s*([\d.eE+\-]+)\)')


def var(k):
    return np.array([float(m.group(2)) for m in map(G.search, open(basin / f'results{k}.out')) if m])


def resid(x, tau):
    a = 1 / np.asarray(x)
    return np.array([tau[i] - x[i] - 1 / (a.sum() - a[i]) for i in range(6)])


#basin-scale covariance of P, E, Q and I from their posterior variances
v = {k: var(k) for k in 'SPEQI'}
vS0 = float(G.search(open(basin / 'resultsS0.out').read()).group(2))
phi = np.array([1, 1, -1, -1, 1])
dates = pd.date_range('2003-01-01', periods=len(v['S']), freq='MS')
for t, dt in enumerate(dates):
    tau = np.array([1 / v['S'][t], 1 / (vS0 if t == 0 else v['S'][t - 1]),
                    1 / v['P'][t], 1 / v['E'][t], 1 / v['Q'][t], 1 / v['I'][t]])
    tf = fsolve(lambda x: resid(x, tau), tau / 2)
    #refer to Eq. 2 in the manuscript
    V = np.linalg.inv(np.outer(phi, phi) * tf[0] + np.diag(tf[1:]))
    np.savetxt(out / f'vBasinPost_{dt:%Y.%m.%d}.csv', V[1:, 1:], delimiter=',')
