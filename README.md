# Grid-based soil water balance data fusion

[![DOI](https://img.shields.io/badge/DOI-10.5281%2Fzenodo.24721463-blue)](https://doi.org/10.5281/zenodo.24721463) [![GitHub](https://img.shields.io/badge/GitHub-GridBasedSoilWaterBalanceDataFusion-181717?logo=github)](https://github.com/RoyaAMourad/GridBasedSoilWaterBalanceDataFusion)

This repository provides a tool for grid-based soil water balance data fusion of a river basin used for estimating all spatial variables in the monthly 250m grid-based 1-meter depth soil water balance model.

## Tools

* `1_total_water_balance`: combining and jointly calibrating the multi-scale water balance variables ([Mourad et al., 2026](#mourad2026)).
* `2_downscaling`: downscaling the different variables like P, E and C.
* `3_storage_error_model`: assigning a basin-scale and a grid-scale error model to the storage product.
* `4_gridscale_SWB`: running the grid-scale soil water balance data fusion.

## References

<a id="mourad2026"></a>Mourad, R., Schoups, G., Rajendran, V., and Bastiaanssen, W.: Joint calibration of multi-scale hydrological data sets using probabilistic water balance data fusion: methodology and application to the irrigated Hindon River Basin, India, Hydrol. Earth Syst. Sci., 30, 525–551, https://doi.org/10.5194/hess-30-525-2026, 2026

<a id="schoups2021"></a>Schoups, G., and Nasseri, M. (2021). GRACEfully closing the water balance: a data-driven probabilistic approach applied to river basins in Iran. Water Resources Research, 57, e2020WR029071, https://doi.org/10.1029/2020WR029071.

![Python](https://img.shields.io/badge/Python-3.11-3776AB?logo=python&logoColor=white) ![C#](https://img.shields.io/badge/C%23-239120?logo=dotnet&logoColor=white) ![Infer.NET](https://img.shields.io/badge/Infer.NET-0.4-5C2D91) ![NumPy](https://img.shields.io/badge/NumPy-013243?logo=numpy&logoColor=white) ![pandas](https://img.shields.io/badge/pandas-150458?logo=pandas&logoColor=white) ![SciPy](https://img.shields.io/badge/SciPy-8CAAE6?logo=scipy&logoColor=white) ![rasterio](https://img.shields.io/badge/rasterio-3A3A3A) ![GPyTorch](https://img.shields.io/badge/GPyTorch-6A1B9A) ![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)
