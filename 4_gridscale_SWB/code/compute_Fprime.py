#!/usr/bin/env python
#coding: utf-8
#Usage: python compute_Fprime.py

import os
import sys

import numpy as np
import pandas as pd
import rasterio

os.chdir(os.path.dirname(os.path.abspath(sys.argv[0])))
src = '../output'
dst = '../output_Fprime'
os.makedirs(os.path.join(dst, 'F_smoothed_tif'), exist_ok=True)


def rd(m, p, d):
    with rasterio.open(os.path.join(src, f'{m}_smoothed_tif', f'{p}{m}smoothed_{d}.tif')) as s:
        return s.read(1).astype(np.float64), s.profile


def wr(p, d, a, prof):
    prof = dict(prof)
    prof.update(dtype='float32', count=1)
    with rasterio.open(os.path.join(dst, 'F_smoothed_tif', f'{p}Fsmoothed_{d}.tif'), 'w', **prof) as o:
        o.write(a.astype(np.float32), 1)


b = pd.read_csv(os.path.join(src, 'basin_summary_joint.csv'), dtype={'date': str})
dates = list(b.date)
shift = []
for i, d in enumerate(dates):
    mF, prof = rd('F', 'm', d)
    sF, _ = rd('F', 's', d)
    ok = mF > -9000
    if i == 0:
        mFp, sFp = mF, sF
        shift.append(0.0)
    else:
        mSp, _ = rd('S', 'm', dates[i - 1])
        sSp, _ = rd('S', 's', dates[i - 1])
        mS0, _ = rd('S0', 'm', d)
        #refer to Eq. 1 in the manuscript
        #use the fused storage of the previous month, not its carried form
        mFp = mF + (mS0 - mSp)
        sFp = np.sqrt(np.maximum(sF ** 2 - sSp ** 2, 1e-6))
        shift.append(float(np.mean((mS0 - mSp)[ok])))
    mFp[~ok] = np.nan
    sFp[~ok] = np.nan
    wr('m', d, mFp, prof)
    wr('s', d, sFp, prof)

#basin summary for F'
b2 = b.copy()
sS0 = np.r_[b.sPostSsw0.values[0], b.sPostSsw.values[:-1]]
b2['mPostF'] = b.mPostF.values + np.array(shift)
b2['sPostF'] = np.sqrt(np.maximum(b.sPostF.values ** 2 - b.sPostSsw0.values ** 2 + sS0 ** 2, 1e-6))
b2['mPostSsw0'] = np.r_[b.mPostSsw0.values[0], b.mPostSsw.values[:-1]]
b2['sPostSsw0'] = sS0
b2.to_csv(os.path.join(dst, 'basin_summary_joint.csv'), index=False)
print(f'{len(dates)} months -> {os.path.abspath(dst)}')
