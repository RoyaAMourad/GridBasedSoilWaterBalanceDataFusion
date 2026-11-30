#!/usr/bin/env python
#coding: utf-8
#Usage: python run_datafusion.py

import error_models
from solver import run_fusion

config = {
    'output_dir':    '../output',
    'theta_res_tif': '../input/theta_res.tif',
    'theta_sat_tif': '../input/theta_sat.tif',
    'template_file': '../input/WaPOR_ETa_2003.01.01.tif',
    'lowrank_npz':   '../input/lowrank_factors.npz',
    's0_mean_tif':   '../input/RF_S0_mean_2002.12.01.tif',
    's0_std_tif':    '../input/RF_S0_std_seasonalcv_2002.12.01.tif',
    'scalars_csv':   '../../2_downscaling/output/P_E_C_grid_priors/basin_joint_scalars.csv',
    'srz_obs_xlsx':  '../input/SrzObs.xlsx',
    'anomaly_mean_npz': '../input/storage_anomaly_mean.npz',
    'anomaly_sd_npz':   '../input/storage_anomaly_sd.npz',
    'folders': {
        'mpostp':  '../../2_downscaling/output/P_E_C_grid_priors/mPostP',
        'spriorp': '../../2_downscaling/output/P_E_C_grid_priors/sPriorP',
        'mposte':  '../../2_downscaling/output/P_E_C_grid_priors/mPostE',
        'spriore': '../../2_downscaling/output/P_E_C_grid_priors/sPriorE',
        'kp':      '../../2_downscaling/output/P_E_C_grid_priors/KP',
        'ke':      '../../2_downscaling/output/P_E_C_grid_priors/KE',
        'qirr':    '../../2_downscaling/output/mPostQirr',
        'sqirr':   '../../2_downscaling/output/sPostQirr',
        'qrain':   '../../2_downscaling/output/mPostQrain',
        'sqrain':  '../../2_downscaling/output/sPostQrain',
        'c':       '../../2_downscaling/output/C',
        'emax':    '../input/Emax',
    },
}
config['f_prior'] = error_models.f_prior

if __name__ == '__main__':
    run_fusion(config)
