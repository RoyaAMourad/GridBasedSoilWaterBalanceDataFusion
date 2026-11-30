#Usage: python build_PStd.py <Pmin folder> <Pmax folder> <lowrank_factors.npz> <basin folder>
import sys
from pathlib import Path

import numpy as np
import rasterio

pmin, pmax, basin = Path(sys.argv[1]), Path(sys.argv[2]), Path(sys.argv[4])
lr = np.load(sys.argv[3])
U, s, valid = lr['U'].astype(np.float64), lr['s'].astype(np.float64), lr['valid_mask'].astype(bool)
n = int(valid.sum())


def read(p):
    with rasterio.open(p) as f:
        return f.read(1).astype(np.float64).ravel()[valid]


#basin-scale P error from the spread of the P products
PStd = []
for f in sorted(pmin.glob('Pmin_*.tif')):
    d = 0.25 * np.abs(read(pmax / f.name.replace('Pmin', 'Pmax')) - read(f))
    PStd.append(np.sqrt(np.mean(d * (U @ (s * (U.T @ (d / n)))))))
np.savetxt(basin / 'gpmErrorC.txt', PStd, fmt='%.9f')
