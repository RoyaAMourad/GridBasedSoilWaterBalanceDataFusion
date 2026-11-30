#pragma warning disable 1570, 1591

using System;
using Microsoft.ML.Probabilistic;
using Microsoft.ML.Probabilistic.Distributions;
using Microsoft.ML.Probabilistic.Math;
using Microsoft.ML.Probabilistic.Factors;
using Microsoft.ML.Probabilistic.Collections;

namespace WaterBalanceDataFusion
{
	public partial class WaterBalanceDataFusion_EP : IGeneratedAlgorithm
	{
		#region Fields
		public double A;
		public Gamma A_marginal_F;
		public double aI;
		public Gamma aI_marginal_F;
		public double aQ;
		public Gamma aQ_marginal_F;
		public double bQ;
		public Gamma bQ_marginal_F;
		public bool Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone;
		public bool Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone;
		public bool Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isInitialised;
		public bool Changed_EObs1_EObs2_EStd_Nt_Par_isDone;
		public bool Changed_EObs1_EObs2_Nt_Par_isDone;
		public bool Changed_EObs1_Nt_Par_isDone;
		public bool Changed_EObs2_Nt_Par_isDone;
		public bool Changed_EStd_Nt_Par_isDone;
		public bool Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isDone;
		public bool Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised;
		public bool Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isDone;
		public bool Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised;
		public bool Changed_IObs_Nt_Par_isDone;
		public bool Changed_mQbf_Nt_vQbf_isDone;
		public bool Changed_mQesc_Nt_vQesc_isDone;
		public bool Changed_mQrain_Nt_vQrain_isDone;
		public bool Changed_Nt_isDone;
		public bool Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isDone;
		public bool Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised;
		public bool Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isDone;
		public bool Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised;
		public bool Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isDone;
		public bool Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised;
		public bool Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isDone;
		public bool Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised;
		public bool Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isDone;
		public bool Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised;
		public bool Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isDone;
		public bool Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised;
		public bool Changed_Nt_Par_isDone;
		public bool Changed_Nt_Par_PObs1_isDone;
		public bool Changed_Nt_Par_PObs1_PObs2_isDone;
		public bool Changed_Nt_Par_PObs1_PObs2_PStd_isDone;
		public bool Changed_Nt_Par_PObs2_isDone;
		public bool Changed_Nt_Par_PStd_isDone;
		public bool Changed_Nt_Par_QGauge_QObs_QObsVar_isDone;
		public bool Changed_Nt_Par_QObs_isDone;
		public bool Changed_Nt_Par_QObs_QObsVar_isDone;
		public bool Changed_Nt_Par_SObs_isDone;
		public bool Changed_Nt_SObs_isDone;
		public bool Changed_Nt_vQext_isDone;
		public bool Changed_Par_isDone;
		public bool Constant_isDone;
		public double Delta;
		public Beta Delta_marginal_F;
		public DistributionStructArray<Gaussian,double> E_F;
		public DistributionStructArray<Gaussian,double> E_marginal_F;
		public Gaussian[][] E_uses_B;
		public Gaussian[][] E_uses_F;
		private double[] EObs1_field;
		private double[] EObs2_field;
		private double[] EStd_field;
		public Bernoulli evidence_marginal_F;
		public double fE;
		public Gamma fE_marginal_F;
		public Gaussian[] I_0_0__B;
		public DistributionStructArray<Gaussian,double> I_F;
		public Gaussian[] I_index0_0__B;
		public DistributionStructArray<Gaussian,double> I_marginal_F;
		public Gaussian[][] I_uses_B;
		public Gaussian[][] I_uses_F;
		private double[] IObs_field;
		private double[] mQbf_field;
		private double[] mQesc_field;
		private double[] mQrain_field;
		private int Nt_field;
		private int numberOfIterationsDone;
		public DistributionStructArray<Gaussian,double> P_F;
		public DistributionStructArray<Gaussian,double> P_marginal_F;
		public Gaussian[][] P_uses_B;
		public Gaussian[][] P_uses_F;
		private Vector Par_field;
		private VectorGaussian ParPrior_field;
		private double[] PObs1_field;
		private double[] PObs2_field;
		private double[] PStd_field;
		public DistributionStructArray<Gaussian,double> Q_F;
		public DistributionStructArray<Gaussian,double> Q_marginal_F;
		public DistributionStructArray<Gaussian,double> Q_use_B;
		public Gaussian[][] Q_uses_B;
		public Gaussian[][] Q_uses_F;
		public DistributionStructArray<Gaussian,double> Qbf_F;
		public DistributionStructArray<Gaussian,double> Qbf_marginal_F;
		public DistributionStructArray<Gaussian,double> Qesc_F;
		public DistributionStructArray<Gaussian,double> Qesc_marginal_F;
		public Gaussian[][] Qesc_uses_B;
		public Gaussian[][] Qesc_uses_F;
		public DistributionStructArray<Gaussian,double> Qext_F;
		public DistributionStructArray<Gaussian,double> Qext_marginal_F;
		public Gaussian[][] Qext_uses_B;
		public Gaussian[][] Qext_uses_F;
		private double[] QFix_field;
		private double[] QGauge_field;
		private double[] QObs_field;
		private double[] QObsVar_field;
		public DistributionStructArray<Gaussian,double> Qrain_F;
		public DistributionStructArray<Gaussian,double> Qrain_marginal_F;
		public Gaussian[][] Qrain_uses_B;
		public Gaussian[][] Qrain_uses_F;
		public double rE;
		public Beta rE_marginal_F;
		public double rP;
		public Beta rP_marginal_F;
		public Gaussian[] S_0_0__F;
		public Gaussian[] S_index0_0__F;
		public Gaussian[] S_index0_1__B;
		public DistributionStructArray<Gaussian,double> S_marginal_F;
		public DistributionStructArray<Gaussian,double> S_use_B;
		public Gaussian[][] S_uses_B;
		public Gaussian[][] S_uses_F;
		public Gaussian S0_marginal_F;
		private Gaussian S0Prior_field;
		private double[] SObs_field;
		public double SStd;
		public Gamma SStd_marginal_F;
		public bool[] vbool15;
		public double vdouble0;
		public double vdouble10;
		public Gaussian[] vdouble100_B;
		public double[] vdouble101;
		public double[] vdouble103;
		public double[] vdouble107;
		public double[] vdouble108;
		public Gaussian[] vdouble111_F;
		public Gaussian[] vdouble112_B;
		public Gaussian[] vdouble112_F;
		public Gaussian[] vdouble113_B;
		public Gaussian[] vdouble113_F;
		public Gaussian[] vdouble117_F;
		public Gaussian[] vdouble118_B;
		public Gaussian[] vdouble118_F;
		public Gaussian[] vdouble119_B;
		public Gaussian[] vdouble119_F;
		public double vdouble12;
		public double[] vdouble124;
		public double[] vdouble125;
		public double[] vdouble127;
		public double[] vdouble128;
		public double[] vdouble129;
		public Gaussian[] vdouble130_B;
		public double[] vdouble131;
		public double vdouble14;
		public double vdouble16;
		public double vdouble18;
		public double vdouble2;
		public double vdouble20;
		public double vdouble4;
		public double vdouble52_reduced;
		public double[] vdouble54;
		public double[] vdouble56;
		public double[] vdouble57;
		public double[] vdouble59;
		public double vdouble6;
		public double[] vdouble60;
		public double vdouble64_reduced;
		public double[] vdouble66;
		public double[] vdouble68;
		public double[] vdouble69;
		public double[] vdouble70;
		public double[] vdouble72;
		public double[] vdouble73;
		public double vdouble8;
		public Gaussian[] vdouble84_B;
		public Gaussian[] vdouble84_F;
		public double[] vdouble97;
		public double[] vdouble98;
		public Gaussian[] vdouble99_B;
		private double[] vQbf_field;
		private double[] vQesc_field;
		private double[] vQext_field;
		private double[] vQrain_field;
		public double wE;
		public Beta wE_marginal_F;
		public double wP;
		public Beta wP_marginal_F;
		#endregion

		#region Properties
		public double[] EObs1
		{
			get {
				return this.EObs1_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'EObs1\'");
				}
				this.EObs1_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_EObs1_Nt_Par_isDone = false;
				this.Changed_EObs1_EObs2_Nt_Par_isDone = false;
				this.Changed_EObs1_EObs2_EStd_Nt_Par_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public double[] EObs2
		{
			get {
				return this.EObs2_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'EObs2\'");
				}
				this.EObs2_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_EObs2_Nt_Par_isDone = false;
				this.Changed_EObs1_EObs2_Nt_Par_isDone = false;
				this.Changed_EObs1_EObs2_EStd_Nt_Par_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public double[] EStd
		{
			get {
				return this.EStd_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'EStd\'");
				}
				this.EStd_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_EStd_Nt_Par_isDone = false;
				this.Changed_EObs1_EObs2_EStd_Nt_Par_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public double[] IObs
		{
			get {
				return this.IObs_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'IObs\'");
				}
				this.IObs_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_IObs_Nt_Par_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public double[] mQbf
		{
			get {
				return this.mQbf_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'mQbf\'");
				}
				this.mQbf_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_mQbf_Nt_vQbf_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public double[] mQesc
		{
			get {
				return this.mQesc_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'mQesc\'");
				}
				this.mQesc_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_mQesc_Nt_vQesc_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public double[] mQrain
		{
			get {
				return this.mQrain_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'mQrain\'");
				}
				this.mQrain_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_mQrain_Nt_vQrain_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public int Nt
		{
			get {
				return this.Nt_field;
			}
			set {
				if (this.Nt_field!=value) {
					this.Nt_field = value;
					this.numberOfIterationsDone = 0;
					this.Changed_Nt_isDone = false;
					this.Changed_EStd_Nt_Par_isDone = false;
					this.Changed_EObs2_Nt_Par_isDone = false;
					this.Changed_mQrain_Nt_vQrain_isDone = false;
					this.Changed_mQbf_Nt_vQbf_isDone = false;
					this.Changed_mQesc_Nt_vQesc_isDone = false;
					this.Changed_Nt_Par_PStd_isDone = false;
					this.Changed_Nt_Par_PObs2_isDone = false;
					this.Changed_Nt_Par_isDone = false;
					this.Changed_EObs1_Nt_Par_isDone = false;
					this.Changed_EObs1_EObs2_Nt_Par_isDone = false;
					this.Changed_EObs1_EObs2_EStd_Nt_Par_isDone = false;
					this.Changed_Nt_Par_PObs1_isDone = false;
					this.Changed_Nt_Par_PObs1_PObs2_isDone = false;
					this.Changed_Nt_Par_PObs1_PObs2_PStd_isDone = false;
					this.Changed_IObs_Nt_Par_isDone = false;
					this.Changed_Nt_Par_QObs_isDone = false;
					this.Changed_Nt_Par_QObs_QObsVar_isDone = false;
					this.Changed_Nt_Par_QGauge_QObs_QObsVar_isDone = false;
					this.Changed_Nt_vQext_isDone = false;
					this.Changed_Nt_SObs_isDone = false;
					this.Changed_Nt_Par_SObs_isDone = false;
					this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isDone = false;
					this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isDone = false;
					this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isDone = false;
					this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isDone = false;
					this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
					this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isDone = false;
					this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isDone = false;
					this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isDone = false;
					this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isDone = false;
					this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
				}
			}
		}

		public int NumberOfIterationsDone
		{
			get {
				return this.numberOfIterationsDone;
			}
		}

		public Vector Par
		{
			get {
				return this.Par_field;
			}
			set {
				this.Par_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_Par_isDone = false;
				this.Changed_EStd_Nt_Par_isDone = false;
				this.Changed_EObs2_Nt_Par_isDone = false;
				this.Changed_Nt_Par_PStd_isDone = false;
				this.Changed_Nt_Par_PObs2_isDone = false;
				this.Changed_Nt_Par_isDone = false;
				this.Changed_EObs1_Nt_Par_isDone = false;
				this.Changed_EObs1_EObs2_Nt_Par_isDone = false;
				this.Changed_EObs1_EObs2_EStd_Nt_Par_isDone = false;
				this.Changed_Nt_Par_PObs1_isDone = false;
				this.Changed_Nt_Par_PObs1_PObs2_isDone = false;
				this.Changed_Nt_Par_PObs1_PObs2_PStd_isDone = false;
				this.Changed_IObs_Nt_Par_isDone = false;
				this.Changed_Nt_Par_QObs_isDone = false;
				this.Changed_Nt_Par_QObs_QObsVar_isDone = false;
				this.Changed_Nt_Par_QGauge_QObs_QObsVar_isDone = false;
				this.Changed_Nt_Par_SObs_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isDone = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isDone = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public VectorGaussian ParPrior
		{
			get {
				return this.ParPrior_field;
			}
			set {
				this.ParPrior_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public double[] PObs1
		{
			get {
				return this.PObs1_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'PObs1\'");
				}
				this.PObs1_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_Nt_Par_PObs1_isDone = false;
				this.Changed_Nt_Par_PObs1_PObs2_isDone = false;
				this.Changed_Nt_Par_PObs1_PObs2_PStd_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public double[] PObs2
		{
			get {
				return this.PObs2_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'PObs2\'");
				}
				this.PObs2_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_Nt_Par_PObs2_isDone = false;
				this.Changed_Nt_Par_PObs1_PObs2_isDone = false;
				this.Changed_Nt_Par_PObs1_PObs2_PStd_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public double[] PStd
		{
			get {
				return this.PStd_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'PStd\'");
				}
				this.PStd_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_Nt_Par_PStd_isDone = false;
				this.Changed_Nt_Par_PObs1_PObs2_PStd_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public double[] QFix
		{
			get {
				return this.QFix_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'QFix\'");
				}
				this.QFix_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public double[] QGauge
		{
			get {
				return this.QGauge_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'QGauge\'");
				}
				this.QGauge_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_Nt_Par_QGauge_QObs_QObsVar_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isDone = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public double[] QObs
		{
			get {
				return this.QObs_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'QObs\'");
				}
				this.QObs_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_Nt_Par_QObs_isDone = false;
				this.Changed_Nt_Par_QObs_QObsVar_isDone = false;
				this.Changed_Nt_Par_QGauge_QObs_QObsVar_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isDone = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public double[] QObsVar
		{
			get {
				return this.QObsVar_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'QObsVar\'");
				}
				this.QObsVar_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_Nt_Par_QObs_QObsVar_isDone = false;
				this.Changed_Nt_Par_QGauge_QObs_QObsVar_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isDone = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public Gaussian S0Prior
		{
			get {
				return this.S0Prior_field;
			}
			set {
				if (this.S0Prior_field!=value) {
					this.S0Prior_field = value;
					this.numberOfIterationsDone = 0;
					this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
					this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = false;
					this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isDone = false;
					this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
					this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
					this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
					this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
					this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
					this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised = false;
					this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
				}
			}
		}

		public double[] SObs
		{
			get {
				return this.SObs_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'SObs\'");
				}
				this.SObs_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_Nt_SObs_isDone = false;
				this.Changed_Nt_Par_SObs_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isDone = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public double[] vQbf
		{
			get {
				return this.vQbf_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'vQbf\'");
				}
				this.vQbf_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_mQbf_Nt_vQbf_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public double[] vQesc
		{
			get {
				return this.vQesc_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'vQesc\'");
				}
				this.vQesc_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_mQesc_Nt_vQesc_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public double[] vQext
		{
			get {
				return this.vQext_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'vQext\'");
				}
				this.vQext_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_Nt_vQext_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isDone = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		public double[] vQrain
		{
			get {
				return this.vQrain_field;
			}
			set {
				if ((value!=null)&&(value.Length!=this.Nt)) {
					throw new ArgumentException(((("Provided array of length "+value.Length)+" when length ")+this.Nt)+" was expected for variable \'vQrain\'");
				}
				this.vQrain_field = value;
				this.numberOfIterationsDone = 0;
				this.Changed_mQrain_Nt_vQrain_isDone = false;
				this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = false;
				this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = false;
				this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised = false;
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
		}

		#endregion

		#region Methods
		public Gamma AIMarginal()
		{
			return this.aI_marginal_F;
		}

		public Gamma AMarginal()
		{
			return this.A_marginal_F;
		}

		public Gamma AQMarginal()
		{
			return this.aQ_marginal_F;
		}

		public Gamma BQMarginal()
		{
			return this.bQ_marginal_F;
		}

		private void Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0(int numberOfIterations)
		{
			if (this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone) {
				return ;
			}
			Bernoulli vBernoulli0 = Bernoulli.Uniform();
			this.evidence_marginal_F = Bernoulli.Uniform();
			DistributionStructArray<Bernoulli,bool> evidence_selector_cases_B;
			evidence_selector_cases_B = new DistributionStructArray<Bernoulli,bool>(2);
			for(int _ind0 = 0; _ind0<2; _ind0++) {
				evidence_selector_cases_B[_ind0] = Bernoulli.Uniform();
			}
			Bernoulli[] evidence_selector_cases_0_uses_B;
			evidence_selector_cases_0_uses_B = new Bernoulli[183];
			evidence_selector_cases_0_uses_B[181] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[180] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[179] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[178] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[177] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[176] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[175] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[174] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[173] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[172] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[171] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[170] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[169] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[168] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[167] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[166] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[165] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[164] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[162] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[161] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[160] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[159] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[158] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[157] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[155] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[154] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[153] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[152] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[151] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[150] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[149] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[148] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[147] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[146] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[145] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[144] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[143] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[142] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[141] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[140] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[139] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[138] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[137] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[136] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[135] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[134] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[133] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[132] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[131] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[128] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[127] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[126] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[125] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[123] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[122] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[121] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[120] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[118] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[117] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[116] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[115] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[114] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[113] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[112] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[111] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[110] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[109] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[108] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[107] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[104] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[103] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[102] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[101] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[97] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[96] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[95] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[94] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[92] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[91] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[90] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[88] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[87] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[86] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[85] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[84] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[81] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[80] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[79] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[78] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[74] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[73] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[72] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[71] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[69] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[68] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[67] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[66] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[65] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[64] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[63] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[62] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[61] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[60] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[59] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[58] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[57] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[56] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[53] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[52] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[51] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[50] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[48] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[47] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[46] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[45] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[44] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[43] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[42] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[41] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[40] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[39] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[38] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[37] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[36] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[35] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[34] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[33] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[32] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[31] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[30] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[29] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[28] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[27] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[26] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[25] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[24] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[23] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[22] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[21] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[20] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[19] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[18] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[17] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[16] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[15] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[14] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[13] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[12] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[11] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[10] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[9] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[8] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[7] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[6] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[5] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[4] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[3] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[2] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[1] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[0] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[0] = Bernoulli.FromLogOdds(UnaryOp<Vector>.LogEvidenceRatio<VectorGaussian>(this.Par, this.ParPrior));
			Bernoulli[][] evidence_selector_cases_0_rep13_uses_B;
			evidence_selector_cases_0_rep13_uses_B = new Bernoulli[this.Nt][];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.P_uses_F[index0][0] = Gaussian.Uniform();
				this.P_uses_B[index0][1] = Gaussian.Uniform();
				this.S_uses_F[index0][1] = Gaussian.Uniform();
				this.Q_uses_F[index0][0] = Gaussian.Uniform();
			}
			Gaussian[] Q_0_0__B = new Gaussian[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				if (index0==0) {
					Q_0_0__B[index0] = Gaussian.Uniform();
				}
			}
			Gaussian[] Q_index0_0__B = new Gaussian[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				if (index0>0) {
					Q_index0_0__B[index0] = Gaussian.Uniform();
				}
			}
			Gaussian[] vdouble99_F = new Gaussian[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				vdouble99_F[index0] = Gaussian.Uniform();
			}
			Gaussian[] vdouble111_B = new Gaussian[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				if (index0==0) {
					vdouble111_B[index0] = Gaussian.Uniform();
				}
			}
			Gaussian[] P_0_0__B = new Gaussian[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				if (index0==0) {
					P_0_0__B[index0] = Gaussian.Uniform();
				}
			}
			Gaussian[] vdouble117_B = new Gaussian[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				if (index0>0) {
					vdouble117_B[index0] = Gaussian.Uniform();
				}
			}
			Gaussian[] P_index0_0__B = new Gaussian[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				if (index0>0) {
					P_index0_0__B[index0] = Gaussian.Uniform();
				}
			}
			Gaussian[] E_0_0__B = new Gaussian[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				if (index0==0) {
					E_0_0__B[index0] = Gaussian.Uniform();
				}
			}
			Gaussian[] E_index0_0__B = new Gaussian[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				if (index0>0) {
					E_index0_0__B[index0] = Gaussian.Uniform();
				}
			}
			Gaussian[] S_index0Minus1_0__B = new Gaussian[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				if (index0>0) {
					S_index0Minus1_0__B[index0] = Gaussian.Uniform();
				}
			}
			for(int iteration = this.numberOfIterationsDone; iteration<numberOfIterations; iteration++) {
				for(int index0 = 0; index0<this.Nt; index0++) {
					if (index0==0) {
						this.S_use_B[0] = ReplicateOp_NoDivide.DefAverageConditional<Gaussian>(this.S_uses_B[0], this.S_use_B[0]);
						index0 = this.Nt-1;
						index0 = this.Nt-1;
					}
				}
				for(int index0 = this.Nt-1; index0>=0; index0--) {
					this.E_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.E_uses_B[index0], this.E_F[index0], 1, this.E_uses_F[index0][1]);
					if (index0==0) {
						this.vdouble112_F[index0] = DoublePlusOp.AAverageConditional(this.vdouble111_F[index0], this.E_uses_F[0][1]);
						Q_0_0__B[index0] = DoublePlusOp.BAverageConditional(this.vdouble112_F[index0], this.vdouble113_B[index0]);
						this.Q_uses_B[0][1] = ArrayHelper.SetTo<Gaussian>(this.Q_uses_B[0][1], Q_0_0__B[index0]);
					}
					if (index0>0) {
						this.vdouble118_F[index0] = DoublePlusOp.AAverageConditional(this.vdouble117_F[index0], this.E_uses_F[index0][1]);
						Q_index0_0__B[index0] = DoublePlusOp.BAverageConditional(this.vdouble118_F[index0], this.vdouble119_B[index0]);
						this.Q_uses_B[index0][1] = ArrayHelper.SetTo<Gaussian>(this.Q_uses_B[index0][1], Q_index0_0__B[index0]);
					}
					this.Q_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Q_uses_B[index0], this.Q_F[index0], 0, this.Q_uses_F[index0][0]);
					this.Qesc_uses_B[index0][1] = DoublePlusOp.BAverageConditional(this.vdouble99_B[index0], this.Q_uses_F[index0][0]);
					this.Qesc_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qesc_uses_B[index0], this.Qesc_F[index0], 0, this.Qesc_uses_F[index0][0]);
					this.Qesc_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.Qesc_uses_F[index0][0]);
					this.Qesc_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qesc_uses_B[index0], this.Qesc_F[index0], 1, this.Qesc_uses_F[index0][1]);
					vdouble99_F[index0] = DoublePlusOp.SumAverageConditional(this.Q_uses_F[index0][0], this.Qesc_uses_F[index0][1]);
					this.Qext_uses_B[index0][1] = DoublePlusOp.BAverageConditional(this.vdouble100_B[index0], vdouble99_F[index0]);
					this.Qext_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qext_uses_B[index0], this.Qext_F[index0], 0, this.Qext_uses_F[index0][0]);
					this.Qext_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.Qext_uses_F[index0][0]);
					this.Qext_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qext_uses_B[index0], this.Qext_F[index0], 1, this.Qext_uses_F[index0][1]);
					this.vdouble99_B[index0] = DoublePlusOp.AAverageConditional(this.vdouble100_B[index0], this.Qext_uses_F[index0][1]);
					this.Q_uses_B[index0][0] = DoublePlusOp.AAverageConditional(this.vdouble99_B[index0], this.Qesc_uses_F[index0][1]);
					this.Q_use_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Gaussian>(this.Q_uses_B[index0], this.Q_use_B[index0]);
					this.vdouble84_B[index0] = DoublePlusOp.AAverageConditional(this.Q_use_B[index0], this.QFix[index0]);
					this.Qrain_uses_B[index0][1] = DoublePlusOp.AAverageConditional(this.vdouble84_B[index0], this.Qbf_F[index0]);
					this.Qrain_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qrain_uses_B[index0], this.Qrain_F[index0], 0, this.Qrain_uses_F[index0][0]);
					this.Qrain_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.Qrain_uses_F[index0][0]);
					this.Qrain_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qrain_uses_B[index0], this.Qrain_F[index0], 1, this.Qrain_uses_F[index0][1]);
					this.vdouble84_F[index0] = DoublePlusOp.SumAverageConditional(this.Qrain_uses_F[index0][1], this.Qbf_F[index0]);
					this.Q_F[index0] = DoublePlusOp.SumAverageConditional(this.vdouble84_F[index0], this.QFix[index0]);
					this.Q_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Q_uses_B[index0], this.Q_F[index0], 1, this.Q_uses_F[index0][1]);
					if (index0==0) {
						this.vdouble113_F[index0] = DoublePlusOp.AAverageConditional(this.vdouble112_F[index0], this.Q_uses_F[0][1]);
						this.I_0_0__B[index0] = DoublePlusOp.BAverageConditional(this.S_use_B[0], this.vdouble113_F[index0]);
						this.I_uses_B[0][1] = ArrayHelper.SetTo<Gaussian>(this.I_uses_B[0][1], this.I_0_0__B[index0]);
					}
					if (index0>0) {
						this.S_use_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Gaussian>(this.S_uses_B[index0], this.S_use_B[index0]);
						this.vdouble119_F[index0] = DoublePlusOp.AAverageConditional(this.vdouble118_F[index0], this.Q_uses_F[index0][1]);
						this.I_index0_0__B[index0] = DoublePlusOp.BAverageConditional(this.S_use_B[index0], this.vdouble119_F[index0]);
						this.I_uses_B[index0][1] = ArrayHelper.SetTo<Gaussian>(this.I_uses_B[index0][1], this.I_index0_0__B[index0]);
					}
					this.I_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.I_uses_B[index0], this.I_F[index0], 0, this.I_uses_F[index0][0]);
					this.I_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.I_uses_F[index0][0]);
					this.I_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.I_uses_B[index0], this.I_F[index0], 1, this.I_uses_F[index0][1]);
					if (index0==0) {
						this.vdouble113_B[index0] = DoublePlusOp.AAverageConditional(this.S_use_B[0], this.I_uses_F[0][1]);
						this.vdouble112_B[index0] = DoublePlusOp.SumAverageConditional(this.vdouble113_B[index0], this.Q_uses_F[0][1]);
						vdouble111_B[index0] = DoublePlusOp.SumAverageConditional(this.vdouble112_B[index0], this.E_uses_F[0][1]);
						P_0_0__B[index0] = DoublePlusOp.BAverageConditional(vdouble111_B[index0], this.S0Prior);
						this.P_uses_B[0][1] = ArrayHelper.SetTo<Gaussian>(this.P_uses_B[0][1], P_0_0__B[index0]);
					}
					if (index0>0) {
						this.vdouble119_B[index0] = DoublePlusOp.AAverageConditional(this.S_use_B[index0], this.I_uses_F[index0][1]);
						this.vdouble118_B[index0] = DoublePlusOp.SumAverageConditional(this.vdouble119_B[index0], this.Q_uses_F[index0][1]);
						vdouble117_B[index0] = DoublePlusOp.SumAverageConditional(this.vdouble118_B[index0], this.E_uses_F[index0][1]);
						P_index0_0__B[index0] = DoublePlusOp.BAverageConditional(vdouble117_B[index0], this.S_uses_F[index0-1][0]);
						this.P_uses_B[index0][1] = ArrayHelper.SetTo<Gaussian>(this.P_uses_B[index0][1], P_index0_0__B[index0]);
					}
					this.P_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.P_uses_B[index0], this.P_F[index0], 0, this.P_uses_F[index0][0]);
					this.P_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.P_uses_F[index0][0]);
					this.P_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.P_uses_B[index0], this.P_F[index0], 1, this.P_uses_F[index0][1]);
					if (index0==0) {
						this.vdouble111_F[index0] = DoublePlusOp.SumAverageConditional(this.S0Prior, this.P_uses_F[0][1]);
						E_0_0__B[index0] = DoublePlusOp.BAverageConditional(this.vdouble111_F[index0], this.vdouble112_B[index0]);
						this.E_uses_B[0][1] = ArrayHelper.SetTo<Gaussian>(this.E_uses_B[0][1], E_0_0__B[index0]);
					}
					if (index0>0) {
						this.vdouble117_F[index0] = DoublePlusOp.SumAverageConditional(this.S_uses_F[index0-1][0], this.P_uses_F[index0][1]);
						E_index0_0__B[index0] = DoublePlusOp.BAverageConditional(this.vdouble117_F[index0], this.vdouble118_B[index0]);
						this.E_uses_B[index0][1] = ArrayHelper.SetTo<Gaussian>(this.E_uses_B[index0][1], E_index0_0__B[index0]);
					}
					this.E_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.E_uses_B[index0], this.E_F[index0], 0, this.E_uses_F[index0][0]);
					this.E_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.E_uses_F[index0][0]);
					if (index0>0) {
						S_index0Minus1_0__B[index0] = DoublePlusOp.AAverageConditional(vdouble117_B[index0], this.P_uses_F[index0][1]);
						this.S_uses_B[index0-1][0] = ArrayHelper.SetTo<Gaussian>(this.S_uses_B[index0-1][0], S_index0Minus1_0__B[index0]);
					}
				}
				for(int index0 = 0; index0<this.Nt; index0++) {
					this.P_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.P_uses_B[index0], this.P_F[index0], 1, this.P_uses_F[index0][1]);
					if (index0==0) {
						this.vdouble111_F[index0] = DoublePlusOp.SumAverageConditional(this.S0Prior, this.P_uses_F[0][1]);
						E_0_0__B[index0] = DoublePlusOp.BAverageConditional(this.vdouble111_F[index0], this.vdouble112_B[index0]);
						this.E_uses_B[0][1] = ArrayHelper.SetTo<Gaussian>(this.E_uses_B[0][1], E_0_0__B[index0]);
					}
					if (index0>0) {
						this.vdouble117_F[index0] = DoublePlusOp.SumAverageConditional(this.S_uses_F[index0-1][0], this.P_uses_F[index0][1]);
						E_index0_0__B[index0] = DoublePlusOp.BAverageConditional(this.vdouble117_F[index0], this.vdouble118_B[index0]);
						this.E_uses_B[index0][1] = ArrayHelper.SetTo<Gaussian>(this.E_uses_B[index0][1], E_index0_0__B[index0]);
					}
					this.E_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.E_uses_B[index0], this.E_F[index0], 0, this.E_uses_F[index0][0]);
					this.E_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.E_uses_F[index0][0]);
					this.E_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.E_uses_B[index0], this.E_F[index0], 1, this.E_uses_F[index0][1]);
					if (index0==0) {
						this.vdouble112_F[index0] = DoublePlusOp.AAverageConditional(this.vdouble111_F[index0], this.E_uses_F[0][1]);
						this.vdouble113_F[index0] = DoublePlusOp.AAverageConditional(this.vdouble112_F[index0], this.Q_uses_F[0][1]);
						this.I_0_0__B[index0] = DoublePlusOp.BAverageConditional(this.S_use_B[0], this.vdouble113_F[index0]);
						this.I_uses_B[0][1] = ArrayHelper.SetTo<Gaussian>(this.I_uses_B[0][1], this.I_0_0__B[index0]);
					}
					if (index0>0) {
						this.vdouble118_F[index0] = DoublePlusOp.AAverageConditional(this.vdouble117_F[index0], this.E_uses_F[index0][1]);
						this.vdouble119_F[index0] = DoublePlusOp.AAverageConditional(this.vdouble118_F[index0], this.Q_uses_F[index0][1]);
						this.I_index0_0__B[index0] = DoublePlusOp.BAverageConditional(this.S_use_B[index0], this.vdouble119_F[index0]);
						this.I_uses_B[index0][1] = ArrayHelper.SetTo<Gaussian>(this.I_uses_B[index0][1], this.I_index0_0__B[index0]);
					}
					this.I_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.I_uses_B[index0], this.I_F[index0], 0, this.I_uses_F[index0][0]);
					this.I_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.I_uses_F[index0][0]);
					this.I_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.I_uses_B[index0], this.I_F[index0], 1, this.I_uses_F[index0][1]);
					if (index0==0) {
						this.vdouble113_B[index0] = DoublePlusOp.AAverageConditional(this.S_use_B[0], this.I_uses_F[0][1]);
						Q_0_0__B[index0] = DoublePlusOp.BAverageConditional(this.vdouble112_F[index0], this.vdouble113_B[index0]);
						this.Q_uses_B[0][1] = ArrayHelper.SetTo<Gaussian>(this.Q_uses_B[0][1], Q_0_0__B[index0]);
					}
					if (index0>0) {
						this.vdouble119_B[index0] = DoublePlusOp.AAverageConditional(this.S_use_B[index0], this.I_uses_F[index0][1]);
						Q_index0_0__B[index0] = DoublePlusOp.BAverageConditional(this.vdouble118_F[index0], this.vdouble119_B[index0]);
						this.Q_uses_B[index0][1] = ArrayHelper.SetTo<Gaussian>(this.Q_uses_B[index0][1], Q_index0_0__B[index0]);
					}
					this.Q_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Q_uses_B[index0], this.Q_F[index0], 0, this.Q_uses_F[index0][0]);
					this.Qesc_uses_B[index0][1] = DoublePlusOp.BAverageConditional(this.vdouble99_B[index0], this.Q_uses_F[index0][0]);
					this.Qesc_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qesc_uses_B[index0], this.Qesc_F[index0], 0, this.Qesc_uses_F[index0][0]);
					this.Qesc_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.Qesc_uses_F[index0][0]);
					this.Qesc_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qesc_uses_B[index0], this.Qesc_F[index0], 1, this.Qesc_uses_F[index0][1]);
					vdouble99_F[index0] = DoublePlusOp.SumAverageConditional(this.Q_uses_F[index0][0], this.Qesc_uses_F[index0][1]);
					this.Qext_uses_B[index0][1] = DoublePlusOp.BAverageConditional(this.vdouble100_B[index0], vdouble99_F[index0]);
					this.Qext_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qext_uses_B[index0], this.Qext_F[index0], 0, this.Qext_uses_F[index0][0]);
					this.Qext_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.Qext_uses_F[index0][0]);
					this.Qext_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qext_uses_B[index0], this.Qext_F[index0], 1, this.Qext_uses_F[index0][1]);
					this.vdouble99_B[index0] = DoublePlusOp.AAverageConditional(this.vdouble100_B[index0], this.Qext_uses_F[index0][1]);
					this.Q_uses_B[index0][0] = DoublePlusOp.AAverageConditional(this.vdouble99_B[index0], this.Qesc_uses_F[index0][1]);
					this.Q_use_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Gaussian>(this.Q_uses_B[index0], this.Q_use_B[index0]);
					this.vdouble84_B[index0] = DoublePlusOp.AAverageConditional(this.Q_use_B[index0], this.QFix[index0]);
					this.Qrain_uses_B[index0][1] = DoublePlusOp.AAverageConditional(this.vdouble84_B[index0], this.Qbf_F[index0]);
					this.Qrain_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qrain_uses_B[index0], this.Qrain_F[index0], 0, this.Qrain_uses_F[index0][0]);
					this.Qrain_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.Qrain_uses_F[index0][0]);
					this.Qrain_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qrain_uses_B[index0], this.Qrain_F[index0], 1, this.Qrain_uses_F[index0][1]);
					this.vdouble84_F[index0] = DoublePlusOp.SumAverageConditional(this.Qrain_uses_F[index0][1], this.Qbf_F[index0]);
					this.Q_F[index0] = DoublePlusOp.SumAverageConditional(this.vdouble84_F[index0], this.QFix[index0]);
					this.Q_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Q_uses_B[index0], this.Q_F[index0], 1, this.Q_uses_F[index0][1]);
					if (index0==0) {
						this.vdouble112_B[index0] = DoublePlusOp.SumAverageConditional(this.vdouble113_B[index0], this.Q_uses_F[0][1]);
						vdouble111_B[index0] = DoublePlusOp.SumAverageConditional(this.vdouble112_B[index0], this.E_uses_F[0][1]);
						P_0_0__B[index0] = DoublePlusOp.BAverageConditional(vdouble111_B[index0], this.S0Prior);
						this.P_uses_B[0][1] = ArrayHelper.SetTo<Gaussian>(this.P_uses_B[0][1], P_0_0__B[index0]);
					}
					if (index0>0) {
						this.vdouble118_B[index0] = DoublePlusOp.SumAverageConditional(this.vdouble119_B[index0], this.Q_uses_F[index0][1]);
						vdouble117_B[index0] = DoublePlusOp.SumAverageConditional(this.vdouble118_B[index0], this.E_uses_F[index0][1]);
						P_index0_0__B[index0] = DoublePlusOp.BAverageConditional(vdouble117_B[index0], this.S_uses_F[index0-1][0]);
						this.P_uses_B[index0][1] = ArrayHelper.SetTo<Gaussian>(this.P_uses_B[index0][1], P_index0_0__B[index0]);
					}
					this.P_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.P_uses_B[index0], this.P_F[index0], 0, this.P_uses_F[index0][0]);
					if (index0>0) {
						this.S_index0_0__F[index0] = DoublePlusOp.SumAverageConditional(this.vdouble119_F[index0], this.I_uses_F[index0][1]);
						this.S_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.S_uses_B[index0], this.S_index0_0__F[index0], 0, this.S_uses_F[index0][0]);
					}
					if (index0==0) {
						this.S_0_0__F[index0] = DoublePlusOp.SumAverageConditional(this.vdouble113_F[index0], this.I_uses_F[0][1]);
						this.S_uses_F[0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.S_uses_B[0], this.S_0_0__F[index0], 0, this.S_uses_F[0][0]);
					}
					this.P_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.P_uses_F[index0][0]);
				}
				this.OnProgressChanged(new ProgressChangedEventArgs(iteration));
			}
			Bernoulli[] evidence_selector_cases_0_rep13_B;
			evidence_selector_cases_0_rep13_B = new Bernoulli[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep13_uses_B[index0] = new Bernoulli[3];
				evidence_selector_cases_0_rep13_uses_B[index0][1] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep13_uses_B[index0][0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep13_uses_B[index0][2] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep13_uses_B[index0][2] = Bernoulli.FromLogOdds(ReplicateOp.LogEvidenceRatio<Gaussian>(this.P_uses_B[index0], this.P_F[index0], this.P_uses_F[index0]));
				evidence_selector_cases_0_rep13_B[index0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep13_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep13_uses_B[index0], evidence_selector_cases_0_rep13_B[index0]);
			}
			evidence_selector_cases_0_uses_B[49] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[49] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep13_B, evidence_selector_cases_0_uses_B[49]);
			Bernoulli[] evidence_selector_cases_0_rep15_B;
			evidence_selector_cases_0_rep15_B = new Bernoulli[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep15_B[index0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep15_B[index0] = Bernoulli.FromLogOdds(IsPositiveOp.LogEvidenceRatio(true, this.P_uses_F[index0][0]));
			}
			evidence_selector_cases_0_uses_B[54] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[54] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep15_B, evidence_selector_cases_0_uses_B[54]);
			bool vbool1_reduced = default(bool);
			if (this.Nt>0) {
				vbool1_reduced = true;
			}
			Bernoulli evidence_selector_cases_0_rep16_B_reduced;
			evidence_selector_cases_0_rep16_B_reduced = default(Bernoulli);
			if (this.Nt>0) {
				evidence_selector_cases_0_rep16_B_reduced = Bernoulli.Uniform();
			}
			Bernoulli[] evidence_selector_cases_0_rep16_B;
			evidence_selector_cases_0_rep16_B = new Bernoulli[this.Nt];
			if (this.Nt>0) {
				evidence_selector_cases_0_rep16_B_reduced = Bernoulli.FromLogOdds(ConstrainEqualOp<bool>.LogEvidenceRatio(true, vbool1_reduced));
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep16_B[index0] = evidence_selector_cases_0_rep16_B_reduced;
				evidence_selector_cases_0_rep16_B[index0] = evidence_selector_cases_0_rep16_B_reduced;
			}
			evidence_selector_cases_0_uses_B[55] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[55] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep16_B, evidence_selector_cases_0_uses_B[55]);
			Bernoulli[][] evidence_selector_cases_0_rep31_uses_B;
			evidence_selector_cases_0_rep31_uses_B = new Bernoulli[this.Nt][];
			Bernoulli[] evidence_selector_cases_0_rep31_B;
			evidence_selector_cases_0_rep31_B = new Bernoulli[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep31_uses_B[index0] = new Bernoulli[3];
				evidence_selector_cases_0_rep31_uses_B[index0][1] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep31_uses_B[index0][0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep31_uses_B[index0][2] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep31_uses_B[index0][2] = Bernoulli.FromLogOdds(ReplicateOp.LogEvidenceRatio<Gaussian>(this.E_uses_B[index0], this.E_F[index0], this.E_uses_F[index0]));
				evidence_selector_cases_0_rep31_B[index0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep31_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep31_uses_B[index0], evidence_selector_cases_0_rep31_B[index0]);
			}
			evidence_selector_cases_0_uses_B[70] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[70] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep31_B, evidence_selector_cases_0_uses_B[70]);
			Bernoulli[] evidence_selector_cases_0_rep33_B;
			evidence_selector_cases_0_rep33_B = new Bernoulli[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep33_B[index0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep33_B[index0] = Bernoulli.FromLogOdds(IsPositiveOp.LogEvidenceRatio(true, this.E_uses_F[index0][0]));
			}
			evidence_selector_cases_0_uses_B[75] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[75] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep33_B, evidence_selector_cases_0_uses_B[75]);
			bool vbool3_reduced = default(bool);
			if (this.Nt>0) {
				vbool3_reduced = true;
			}
			Bernoulli evidence_selector_cases_0_rep34_B_reduced;
			evidence_selector_cases_0_rep34_B_reduced = default(Bernoulli);
			if (this.Nt>0) {
				evidence_selector_cases_0_rep34_B_reduced = Bernoulli.Uniform();
			}
			Bernoulli[] evidence_selector_cases_0_rep34_B;
			evidence_selector_cases_0_rep34_B = new Bernoulli[this.Nt];
			if (this.Nt>0) {
				evidence_selector_cases_0_rep34_B_reduced = Bernoulli.FromLogOdds(ConstrainEqualOp<bool>.LogEvidenceRatio(true, vbool3_reduced));
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep34_B[index0] = evidence_selector_cases_0_rep34_B_reduced;
				evidence_selector_cases_0_rep34_B[index0] = evidence_selector_cases_0_rep34_B_reduced;
			}
			evidence_selector_cases_0_uses_B[76] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[76] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep34_B, evidence_selector_cases_0_uses_B[76]);
			Bernoulli[][] evidence_selector_cases_0_rep35_uses_B;
			evidence_selector_cases_0_rep35_uses_B = new Bernoulli[this.Nt][];
			Bernoulli[] evidence_selector_cases_0_rep35_B;
			evidence_selector_cases_0_rep35_B = new Bernoulli[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep35_uses_B[index0] = new Bernoulli[3];
				evidence_selector_cases_0_rep35_uses_B[index0][1] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep35_uses_B[index0][0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep35_uses_B[index0][2] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep35_uses_B[index0][2] = Bernoulli.FromLogOdds(ReplicateOp.LogEvidenceRatio<Gaussian>(this.Qrain_uses_B[index0], this.Qrain_F[index0], this.Qrain_uses_F[index0]));
				evidence_selector_cases_0_rep35_B[index0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep35_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep35_uses_B[index0], evidence_selector_cases_0_rep35_B[index0]);
			}
			evidence_selector_cases_0_uses_B[77] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[77] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep35_B, evidence_selector_cases_0_uses_B[77]);
			Bernoulli[] evidence_selector_cases_0_rep37_B;
			evidence_selector_cases_0_rep37_B = new Bernoulli[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep37_B[index0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep37_B[index0] = Bernoulli.FromLogOdds(IsPositiveOp.LogEvidenceRatio(true, this.Qrain_uses_F[index0][0]));
			}
			evidence_selector_cases_0_uses_B[82] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[82] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep37_B, evidence_selector_cases_0_uses_B[82]);
			bool vbool5_reduced = default(bool);
			if (this.Nt>0) {
				vbool5_reduced = true;
			}
			Bernoulli evidence_selector_cases_0_rep38_B_reduced;
			evidence_selector_cases_0_rep38_B_reduced = default(Bernoulli);
			if (this.Nt>0) {
				evidence_selector_cases_0_rep38_B_reduced = Bernoulli.Uniform();
			}
			Bernoulli[] evidence_selector_cases_0_rep38_B;
			evidence_selector_cases_0_rep38_B = new Bernoulli[this.Nt];
			if (this.Nt>0) {
				evidence_selector_cases_0_rep38_B_reduced = Bernoulli.FromLogOdds(ConstrainEqualOp<bool>.LogEvidenceRatio(true, vbool5_reduced));
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep38_B[index0] = evidence_selector_cases_0_rep38_B_reduced;
				evidence_selector_cases_0_rep38_B[index0] = evidence_selector_cases_0_rep38_B_reduced;
			}
			evidence_selector_cases_0_uses_B[83] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[83] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep38_B, evidence_selector_cases_0_uses_B[83]);
			Bernoulli[][] evidence_selector_cases_0_rep42_uses_B;
			evidence_selector_cases_0_rep42_uses_B = new Bernoulli[this.Nt][];
			Bernoulli[] evidence_selector_cases_0_rep42_B;
			evidence_selector_cases_0_rep42_B = new Bernoulli[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep42_uses_B[index0] = new Bernoulli[3];
				evidence_selector_cases_0_rep42_uses_B[index0][1] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep42_uses_B[index0][0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep42_uses_B[index0][2] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep42_uses_B[index0][2] = Bernoulli.FromLogOdds(ReplicateOp.LogEvidenceRatio<Gaussian>(this.Q_uses_B[index0], this.Q_F[index0], this.Q_uses_F[index0]));
				evidence_selector_cases_0_rep42_B[index0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep42_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep42_uses_B[index0], evidence_selector_cases_0_rep42_B[index0]);
			}
			evidence_selector_cases_0_uses_B[89] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[89] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep42_B, evidence_selector_cases_0_uses_B[89]);
			Bernoulli[][] evidence_selector_cases_0_rep43_uses_B;
			evidence_selector_cases_0_rep43_uses_B = new Bernoulli[this.Nt][];
			Bernoulli[] evidence_selector_cases_0_rep43_B;
			evidence_selector_cases_0_rep43_B = new Bernoulli[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep43_uses_B[index0] = new Bernoulli[3];
				evidence_selector_cases_0_rep43_uses_B[index0][1] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep43_uses_B[index0][0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep43_uses_B[index0][2] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep43_uses_B[index0][2] = Bernoulli.FromLogOdds(ReplicateOp.LogEvidenceRatio<Gaussian>(this.Qesc_uses_B[index0], this.Qesc_F[index0], this.Qesc_uses_F[index0]));
				evidence_selector_cases_0_rep43_B[index0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep43_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep43_uses_B[index0], evidence_selector_cases_0_rep43_B[index0]);
			}
			evidence_selector_cases_0_uses_B[93] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[93] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep43_B, evidence_selector_cases_0_uses_B[93]);
			Bernoulli[] evidence_selector_cases_0_rep45_B;
			evidence_selector_cases_0_rep45_B = new Bernoulli[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep45_B[index0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep45_B[index0] = Bernoulli.FromLogOdds(IsPositiveOp.LogEvidenceRatio(true, this.Qesc_uses_F[index0][0]));
			}
			evidence_selector_cases_0_uses_B[98] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[98] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep45_B, evidence_selector_cases_0_uses_B[98]);
			bool vbool7_reduced = default(bool);
			if (this.Nt>0) {
				vbool7_reduced = true;
			}
			Bernoulli evidence_selector_cases_0_rep46_B_reduced;
			evidence_selector_cases_0_rep46_B_reduced = default(Bernoulli);
			if (this.Nt>0) {
				evidence_selector_cases_0_rep46_B_reduced = Bernoulli.Uniform();
			}
			Bernoulli[] evidence_selector_cases_0_rep46_B;
			evidence_selector_cases_0_rep46_B = new Bernoulli[this.Nt];
			if (this.Nt>0) {
				evidence_selector_cases_0_rep46_B_reduced = Bernoulli.FromLogOdds(ConstrainEqualOp<bool>.LogEvidenceRatio(true, vbool7_reduced));
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep46_B[index0] = evidence_selector_cases_0_rep46_B_reduced;
				evidence_selector_cases_0_rep46_B[index0] = evidence_selector_cases_0_rep46_B_reduced;
			}
			evidence_selector_cases_0_uses_B[99] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[99] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep46_B, evidence_selector_cases_0_uses_B[99]);
			Bernoulli[][] evidence_selector_cases_0_rep47_uses_B;
			evidence_selector_cases_0_rep47_uses_B = new Bernoulli[this.Nt][];
			Bernoulli[] evidence_selector_cases_0_rep47_B;
			evidence_selector_cases_0_rep47_B = new Bernoulli[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep47_uses_B[index0] = new Bernoulli[3];
				evidence_selector_cases_0_rep47_uses_B[index0][1] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep47_uses_B[index0][0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep47_uses_B[index0][2] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep47_uses_B[index0][2] = Bernoulli.FromLogOdds(ReplicateOp.LogEvidenceRatio<Gaussian>(this.Qext_uses_B[index0], this.Qext_F[index0], this.Qext_uses_F[index0]));
				evidence_selector_cases_0_rep47_B[index0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep47_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep47_uses_B[index0], evidence_selector_cases_0_rep47_B[index0]);
			}
			evidence_selector_cases_0_uses_B[100] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[100] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep47_B, evidence_selector_cases_0_uses_B[100]);
			Bernoulli[] evidence_selector_cases_0_rep49_B;
			evidence_selector_cases_0_rep49_B = new Bernoulli[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep49_B[index0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep49_B[index0] = Bernoulli.FromLogOdds(IsPositiveOp.LogEvidenceRatio(true, this.Qext_uses_F[index0][0]));
			}
			evidence_selector_cases_0_uses_B[105] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[105] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep49_B, evidence_selector_cases_0_uses_B[105]);
			bool vbool9_reduced = default(bool);
			if (this.Nt>0) {
				vbool9_reduced = true;
			}
			Bernoulli evidence_selector_cases_0_rep50_B_reduced;
			evidence_selector_cases_0_rep50_B_reduced = default(Bernoulli);
			if (this.Nt>0) {
				evidence_selector_cases_0_rep50_B_reduced = Bernoulli.Uniform();
			}
			Bernoulli[] evidence_selector_cases_0_rep50_B;
			evidence_selector_cases_0_rep50_B = new Bernoulli[this.Nt];
			if (this.Nt>0) {
				evidence_selector_cases_0_rep50_B_reduced = Bernoulli.FromLogOdds(ConstrainEqualOp<bool>.LogEvidenceRatio(true, vbool9_reduced));
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep50_B[index0] = evidence_selector_cases_0_rep50_B_reduced;
				evidence_selector_cases_0_rep50_B[index0] = evidence_selector_cases_0_rep50_B_reduced;
			}
			evidence_selector_cases_0_uses_B[106] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[106] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep50_B, evidence_selector_cases_0_uses_B[106]);
			Gaussian[] vdouble100_F = new Gaussian[this.Nt];
			Bernoulli[] evidence_selector_cases_0_rep63_B;
			evidence_selector_cases_0_rep63_B = new Bernoulli[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				vdouble100_F[index0] = Gaussian.Uniform();
				vdouble100_F[index0] = DoublePlusOp.SumAverageConditional(vdouble99_F[index0], this.Qext_uses_F[index0][1]);
				evidence_selector_cases_0_rep63_B[index0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep63_B[index0] = Bernoulli.FromLogOdds(GaussianFromMeanAndVarianceOp.LogEvidenceRatio(this.QGauge[index0], vdouble100_F[index0], this.vdouble103[index0]));
			}
			evidence_selector_cases_0_uses_B[119] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[119] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep63_B, evidence_selector_cases_0_uses_B[119]);
			Bernoulli[][] evidence_selector_cases_0_rep68_uses_B;
			evidence_selector_cases_0_rep68_uses_B = new Bernoulli[this.Nt][];
			Bernoulli[] evidence_selector_cases_0_rep68_B;
			evidence_selector_cases_0_rep68_B = new Bernoulli[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep68_uses_B[index0] = new Bernoulli[3];
				evidence_selector_cases_0_rep68_uses_B[index0][1] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep68_uses_B[index0][0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep68_uses_B[index0][2] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep68_uses_B[index0][2] = Bernoulli.FromLogOdds(ReplicateOp.LogEvidenceRatio<Gaussian>(this.I_uses_B[index0], this.I_F[index0], this.I_uses_F[index0]));
				evidence_selector_cases_0_rep68_B[index0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep68_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep68_uses_B[index0], evidence_selector_cases_0_rep68_B[index0]);
			}
			evidence_selector_cases_0_uses_B[124] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[124] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep68_B, evidence_selector_cases_0_uses_B[124]);
			Bernoulli[] evidence_selector_cases_0_rep70_B;
			evidence_selector_cases_0_rep70_B = new Bernoulli[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep70_B[index0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep70_B[index0] = Bernoulli.FromLogOdds(IsPositiveOp.LogEvidenceRatio(true, this.I_uses_F[index0][0]));
			}
			evidence_selector_cases_0_uses_B[129] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[129] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep70_B, evidence_selector_cases_0_uses_B[129]);
			bool vbool11_reduced = default(bool);
			if (this.Nt>0) {
				vbool11_reduced = true;
			}
			Bernoulli evidence_selector_cases_0_rep71_B_reduced;
			evidence_selector_cases_0_rep71_B_reduced = default(Bernoulli);
			if (this.Nt>0) {
				evidence_selector_cases_0_rep71_B_reduced = Bernoulli.Uniform();
			}
			Bernoulli[] evidence_selector_cases_0_rep71_B;
			evidence_selector_cases_0_rep71_B = new Bernoulli[this.Nt];
			if (this.Nt>0) {
				evidence_selector_cases_0_rep71_B_reduced = Bernoulli.FromLogOdds(ConstrainEqualOp<bool>.LogEvidenceRatio(true, vbool11_reduced));
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				evidence_selector_cases_0_rep71_B[index0] = evidence_selector_cases_0_rep71_B_reduced;
				evidence_selector_cases_0_rep71_B[index0] = evidence_selector_cases_0_rep71_B_reduced;
			}
			evidence_selector_cases_0_uses_B[130] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[130] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep71_B, evidence_selector_cases_0_uses_B[130]);
			Bernoulli[] evidence_selector_cases_0_rep97_B;
			evidence_selector_cases_0_rep97_B = new Bernoulli[this.Nt];
			Bernoulli[] evidence_selector_cases_0_rep78_B;
			evidence_selector_cases_0_rep78_B = new Bernoulli[this.Nt];
			Bernoulli[][] evidence_selector_cases_0_rep78_uses_B;
			evidence_selector_cases_0_rep78_uses_B = new Bernoulli[this.Nt][];
			Gaussian[] vdouble130_F = new Gaussian[this.Nt];
			evidence_selector_cases_0_uses_B[156] = Bernoulli.Uniform();
			for(int index0 = 0; index0<this.Nt; index0++) {
				if (index0==0) {
					this.S_uses_F[0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.S_uses_B[0], this.S_0_0__F[index0], 1, this.S_uses_F[0][1]);
					evidence_selector_cases_0_uses_B[156] = Bernoulli.FromLogOdds(ReplicateOp.LogEvidenceRatio<Gaussian>(this.S_uses_B[0], this.S_0_0__F[index0], this.S_uses_F[0]));
				}
				evidence_selector_cases_0_rep78_uses_B[index0] = new Bernoulli[7];
				evidence_selector_cases_0_rep78_uses_B[index0][5] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep78_uses_B[index0][4] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep78_uses_B[index0][3] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep78_uses_B[index0][2] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep78_uses_B[index0][1] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep78_uses_B[index0][0] = Bernoulli.Uniform();
				if (index0>0) {
					this.S_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.S_uses_B[index0], this.S_index0_0__F[index0], 1, this.S_uses_F[index0][1]);
				}
				evidence_selector_cases_0_rep78_uses_B[index0][6] = Bernoulli.Uniform();
				if (index0>0) {
					evidence_selector_cases_0_rep78_uses_B[index0][6] = Bernoulli.FromLogOdds(ReplicateOp.LogEvidenceRatio<Gaussian>(this.S_uses_B[index0], this.S_index0_0__F[index0], this.S_uses_F[index0]));
				}
				evidence_selector_cases_0_rep78_B[index0] = Bernoulli.Uniform();
				evidence_selector_cases_0_rep78_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep78_uses_B[index0], evidence_selector_cases_0_rep78_B[index0]);
				evidence_selector_cases_0_rep97_B[index0] = Bernoulli.Uniform();
				if (!this.vbool15[index0]) {
					vdouble130_F[index0] = Gaussian.Uniform();
					vdouble130_F[index0] = DoublePlusOp.SumAverageConditional(this.S_uses_F[index0][1], this.vdouble129[index0]);
					evidence_selector_cases_0_rep97_B[index0] = Bernoulli.FromLogOdds(GaussianFromMeanAndVarianceOp.LogEvidenceRatio(this.SObs[index0], vdouble130_F[index0], this.vdouble131[index0]));
				}
			}
			evidence_selector_cases_0_uses_B[163] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[163] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep78_B, evidence_selector_cases_0_uses_B[163]);
			evidence_selector_cases_0_uses_B[182] = Bernoulli.Uniform();
			evidence_selector_cases_0_uses_B[182] = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_rep97_B, evidence_selector_cases_0_uses_B[182]);
			Bernoulli evidence_selector_cases_0_B = Bernoulli.Uniform();
			evidence_selector_cases_0_B = ReplicateOp_NoDivide.DefAverageConditional<Bernoulli>(evidence_selector_cases_0_uses_B, evidence_selector_cases_0_B);
			evidence_selector_cases_B[0] = ArrayHelper.SetTo<Bernoulli>(evidence_selector_cases_B[0], evidence_selector_cases_0_B);
			Bernoulli evidence_selector_B = default(Bernoulli);
			evidence_selector_B = CasesOp.BAverageConditional(evidence_selector_cases_B);
			this.evidence_marginal_F = VariableOp.MarginalAverageConditional<Bernoulli>(evidence_selector_B, vBernoulli0, this.evidence_marginal_F);
			this.S0_marginal_F = Gaussian.Uniform();
			Gaussian S0_use_B = Gaussian.Uniform();
			Gaussian[] S0_0__B = new Gaussian[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				if (index0==0) {
					S0_0__B[index0] = Gaussian.Uniform();
					S0_0__B[index0] = DoublePlusOp.AAverageConditional(vdouble111_B[index0], this.P_uses_F[0][1]);
					S0_use_B = ArrayHelper.SetTo<Gaussian>(S0_use_B, S0_0__B[index0]);
				}
			}
			this.S0_marginal_F = VariableOp.MarginalAverageConditional<Gaussian>(S0_use_B, this.S0Prior, this.S0_marginal_F);
			this.P_marginal_F = new DistributionStructArray<Gaussian,double>(this.Nt);
			DistributionStructArray<Gaussian,double> P_use_B;
			P_use_B = new DistributionStructArray<Gaussian,double>(this.Nt);
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.P_marginal_F[index0] = Gaussian.Uniform();
				P_use_B[index0] = Gaussian.Uniform();
				P_use_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Gaussian>(this.P_uses_B[index0], P_use_B[index0]);
				this.P_marginal_F[index0] = VariableOp.MarginalAverageConditional<Gaussian>(P_use_B[index0], this.P_F[index0], this.P_marginal_F[index0]);
			}
			this.E_marginal_F = new DistributionStructArray<Gaussian,double>(this.Nt);
			DistributionStructArray<Gaussian,double> E_use_B;
			E_use_B = new DistributionStructArray<Gaussian,double>(this.Nt);
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.E_marginal_F[index0] = Gaussian.Uniform();
				E_use_B[index0] = Gaussian.Uniform();
				E_use_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Gaussian>(this.E_uses_B[index0], E_use_B[index0]);
				this.E_marginal_F[index0] = VariableOp.MarginalAverageConditional<Gaussian>(E_use_B[index0], this.E_F[index0], this.E_marginal_F[index0]);
			}
			this.Qrain_marginal_F = new DistributionStructArray<Gaussian,double>(this.Nt);
			DistributionStructArray<Gaussian,double> Qrain_use_B;
			Qrain_use_B = new DistributionStructArray<Gaussian,double>(this.Nt);
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Qrain_marginal_F[index0] = Gaussian.Uniform();
				Qrain_use_B[index0] = Gaussian.Uniform();
				Qrain_use_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Gaussian>(this.Qrain_uses_B[index0], Qrain_use_B[index0]);
				this.Qrain_marginal_F[index0] = VariableOp.MarginalAverageConditional<Gaussian>(Qrain_use_B[index0], this.Qrain_F[index0], this.Qrain_marginal_F[index0]);
			}
			this.Qbf_marginal_F = new DistributionStructArray<Gaussian,double>(this.Nt);
			DistributionStructArray<Gaussian,double> Qbf_use_B;
			Qbf_use_B = new DistributionStructArray<Gaussian,double>(this.Nt);
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Qbf_marginal_F[index0] = Gaussian.Uniform();
				Qbf_use_B[index0] = Gaussian.Uniform();
				Qbf_use_B[index0] = DoublePlusOp.BAverageConditional(this.vdouble84_B[index0], this.Qrain_uses_F[index0][1]);
				this.Qbf_marginal_F[index0] = VariableOp.MarginalAverageConditional<Gaussian>(Qbf_use_B[index0], this.Qbf_F[index0], this.Qbf_marginal_F[index0]);
			}
			this.Q_marginal_F = new DistributionStructArray<Gaussian,double>(this.Nt);
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Q_marginal_F[index0] = Gaussian.Uniform();
				this.Q_marginal_F[index0] = DerivedVariableOp.MarginalAverageConditional<Gaussian>(this.Q_use_B[index0], this.Q_F[index0], this.Q_marginal_F[index0]);
			}
			this.Qesc_marginal_F = new DistributionStructArray<Gaussian,double>(this.Nt);
			DistributionStructArray<Gaussian,double> Qesc_use_B;
			Qesc_use_B = new DistributionStructArray<Gaussian,double>(this.Nt);
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Qesc_marginal_F[index0] = Gaussian.Uniform();
				Qesc_use_B[index0] = Gaussian.Uniform();
				Qesc_use_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Gaussian>(this.Qesc_uses_B[index0], Qesc_use_B[index0]);
				this.Qesc_marginal_F[index0] = VariableOp.MarginalAverageConditional<Gaussian>(Qesc_use_B[index0], this.Qesc_F[index0], this.Qesc_marginal_F[index0]);
			}
			this.Qext_marginal_F = new DistributionStructArray<Gaussian,double>(this.Nt);
			DistributionStructArray<Gaussian,double> Qext_use_B;
			Qext_use_B = new DistributionStructArray<Gaussian,double>(this.Nt);
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Qext_marginal_F[index0] = Gaussian.Uniform();
				Qext_use_B[index0] = Gaussian.Uniform();
				Qext_use_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Gaussian>(this.Qext_uses_B[index0], Qext_use_B[index0]);
				this.Qext_marginal_F[index0] = VariableOp.MarginalAverageConditional<Gaussian>(Qext_use_B[index0], this.Qext_F[index0], this.Qext_marginal_F[index0]);
			}
			this.I_marginal_F = new DistributionStructArray<Gaussian,double>(this.Nt);
			DistributionStructArray<Gaussian,double> I_use_B;
			I_use_B = new DistributionStructArray<Gaussian,double>(this.Nt);
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.I_marginal_F[index0] = Gaussian.Uniform();
				I_use_B[index0] = Gaussian.Uniform();
				I_use_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Gaussian>(this.I_uses_B[index0], I_use_B[index0]);
				this.I_marginal_F[index0] = VariableOp.MarginalAverageConditional<Gaussian>(I_use_B[index0], this.I_F[index0], this.I_marginal_F[index0]);
			}
			this.S_marginal_F = new DistributionStructArray<Gaussian,double>(this.Nt);
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.S_marginal_F[index0] = Gaussian.Uniform();
				if (index0==0) {
					this.S_marginal_F[0] = DerivedVariableOp.MarginalAverageConditional<Gaussian>(this.S_use_B[0], this.S_0_0__F[index0], this.S_marginal_F[0]);
				}
				if (index0>0) {
					this.S_marginal_F[index0] = DerivedVariableOp.MarginalAverageConditional<Gaussian>(this.S_use_B[index0], this.S_index0_0__F[index0], this.S_marginal_F[index0]);
				}
			}
			this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = true;
		}

		private void Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33(bool initialise)
		{
			if (this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone&&((!initialise)||this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isInitialised)) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				if (index0>0) {
					this.S_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.S_uses_B[index0], this.S_index0_0__F[index0], 0, this.S_uses_F[index0][0]);
				}
				this.Qesc_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qesc_uses_B[index0], this.Qesc_F[index0], 0, this.Qesc_uses_F[index0][0]);
				this.Qesc_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.Qesc_uses_F[index0][0]);
				this.Qesc_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qesc_uses_B[index0], this.Qesc_F[index0], 1, this.Qesc_uses_F[index0][1]);
				this.Qext_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qext_uses_B[index0], this.Qext_F[index0], 0, this.Qext_uses_F[index0][0]);
				this.Qext_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.Qext_uses_F[index0][0]);
				this.Qext_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qext_uses_B[index0], this.Qext_F[index0], 1, this.Qext_uses_F[index0][1]);
				this.vdouble99_B[index0] = DoublePlusOp.AAverageConditional(this.vdouble100_B[index0], this.Qext_uses_F[index0][1]);
				this.Q_uses_B[index0][0] = DoublePlusOp.AAverageConditional(this.vdouble99_B[index0], this.Qesc_uses_F[index0][1]);
				this.Q_use_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Gaussian>(this.Q_uses_B[index0], this.Q_use_B[index0]);
				this.vdouble84_B[index0] = DoublePlusOp.AAverageConditional(this.Q_use_B[index0], this.QFix[index0]);
				this.Qrain_uses_B[index0][1] = DoublePlusOp.AAverageConditional(this.vdouble84_B[index0], this.Qbf_F[index0]);
				this.Qrain_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qrain_uses_B[index0], this.Qrain_F[index0], 0, this.Qrain_uses_F[index0][0]);
				this.Qrain_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.Qrain_uses_F[index0][0]);
				this.Qrain_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qrain_uses_B[index0], this.Qrain_F[index0], 1, this.Qrain_uses_F[index0][1]);
				this.vdouble84_F[index0] = DoublePlusOp.SumAverageConditional(this.Qrain_uses_F[index0][1], this.Qbf_F[index0]);
				this.Q_F[index0] = DoublePlusOp.SumAverageConditional(this.vdouble84_F[index0], this.QFix[index0]);
				this.Q_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Q_uses_B[index0], this.Q_F[index0], 1, this.Q_uses_F[index0][1]);
				this.E_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.E_uses_B[index0], this.E_F[index0], 0, this.E_uses_F[index0][0]);
				this.E_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.E_uses_F[index0][0]);
				this.E_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.E_uses_B[index0], this.E_F[index0], 1, this.E_uses_F[index0][1]);
				this.P_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.P_uses_B[index0], this.P_F[index0], 1, this.P_uses_F[index0][1]);
				if (index0==0) {
					this.vdouble111_F[index0] = DoublePlusOp.SumAverageConditional(this.S0Prior, this.P_uses_F[0][1]);
					this.vdouble112_F[index0] = DoublePlusOp.AAverageConditional(this.vdouble111_F[index0], this.E_uses_F[0][1]);
					this.vdouble113_F[index0] = DoublePlusOp.AAverageConditional(this.vdouble112_F[index0], this.Q_uses_F[0][1]);
					this.I_0_0__B[index0] = DoublePlusOp.BAverageConditional(this.S_use_B[0], this.vdouble113_F[index0]);
					this.I_uses_B[0][1] = ArrayHelper.SetTo<Gaussian>(this.I_uses_B[0][1], this.I_0_0__B[index0]);
				}
				if (index0>0) {
					this.vdouble117_F[index0] = DoublePlusOp.SumAverageConditional(this.S_uses_F[index0-1][0], this.P_uses_F[index0][1]);
					this.vdouble118_F[index0] = DoublePlusOp.AAverageConditional(this.vdouble117_F[index0], this.E_uses_F[index0][1]);
					this.vdouble119_F[index0] = DoublePlusOp.AAverageConditional(this.vdouble118_F[index0], this.Q_uses_F[index0][1]);
					this.I_index0_0__B[index0] = DoublePlusOp.BAverageConditional(this.S_use_B[index0], this.vdouble119_F[index0]);
					this.I_uses_B[index0][1] = ArrayHelper.SetTo<Gaussian>(this.I_uses_B[index0][1], this.I_index0_0__B[index0]);
				}
				this.I_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.I_uses_B[index0], this.I_F[index0], 0, this.I_uses_F[index0][0]);
				this.I_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.I_uses_F[index0][0]);
				this.I_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.I_uses_B[index0], this.I_F[index0], 1, this.I_uses_F[index0][1]);
				if (index0==0) {
					this.S_0_0__F[index0] = DoublePlusOp.SumAverageConditional(this.vdouble113_F[index0], this.I_uses_F[0][1]);
					this.S_uses_F[0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.S_uses_B[0], this.S_0_0__F[index0], 0, this.S_uses_F[0][0]);
					this.vdouble113_B[index0] = DoublePlusOp.AAverageConditional(this.S_use_B[0], this.I_uses_F[0][1]);
					this.vdouble112_B[index0] = DoublePlusOp.SumAverageConditional(this.vdouble113_B[index0], this.Q_uses_F[0][1]);
				}
				if (index0>0) {
					this.vdouble119_B[index0] = DoublePlusOp.AAverageConditional(this.S_use_B[index0], this.I_uses_F[index0][1]);
					this.vdouble118_B[index0] = DoublePlusOp.SumAverageConditional(this.vdouble119_B[index0], this.Q_uses_F[index0][1]);
				}
			}
			for(int index0 = this.Nt-1; index0>=0; index0--) {
				if (index0>0) {
					this.vdouble117_F[index0] = DoublePlusOp.SumAverageConditional(this.S_uses_F[index0-1][0], this.P_uses_F[index0][1]);
				}
			}
			this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = true;
			this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isInitialised = true;
		}

		private void Changed_EObs1_EObs2_EStd_Nt_Par()
		{
			if (this.Changed_EObs1_EObs2_EStd_Nt_Par_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.E_F[index0] = GaussianFromMeanAndVarianceOp.SampleAverageConditional(this.vdouble70[index0], this.vdouble73[index0]);
			}
			this.Changed_EObs1_EObs2_EStd_Nt_Par_isDone = true;
		}

		private void Changed_EObs1_EObs2_Nt_Par()
		{
			if (this.Changed_EObs1_EObs2_Nt_Par_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.vdouble69[index0] = Factor.Plus(this.vdouble66[index0], this.vdouble68[index0]);
				this.vdouble70[index0] = Factor.Product(this.fE, this.vdouble69[index0]);
			}
			this.Changed_EObs1_EObs2_Nt_Par_isDone = true;
		}

		private void Changed_EObs1_Nt_Par()
		{
			if (this.Changed_EObs1_Nt_Par_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.vdouble66[index0] = Factor.Product(this.vdouble64_reduced, this.EObs1[index0]);
			}
			this.Changed_EObs1_Nt_Par_isDone = true;
		}

		private void Changed_EObs2_Nt_Par()
		{
			if (this.Changed_EObs2_Nt_Par_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.vdouble68[index0] = Factor.Product(this.wE, this.EObs2[index0]);
			}
			this.Changed_EObs2_Nt_Par_isDone = true;
		}

		private void Changed_EStd_Nt_Par()
		{
			if (this.Changed_EStd_Nt_Par_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.vdouble72[index0] = Factor.Product(this.rE, this.EStd[index0]);
				this.vdouble73[index0] = Factor.Product(this.vdouble72[index0], this.vdouble72[index0]);
			}
			this.Changed_EStd_Nt_Par_isDone = true;
		}

		private void Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14(bool initialise)
		{
			if (this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isDone&&((!initialise)||this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised)) {
				return ;
			}
			for(int index0 = this.Nt-1; index0>=0; index0--) {
				this.I_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.I_uses_B[index0], this.I_F[index0], 0, this.I_uses_F[index0][0]);
				this.I_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.I_uses_F[index0][0]);
				this.I_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.I_uses_B[index0], this.I_F[index0], 1, this.I_uses_F[index0][1]);
			}
			this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isDone = true;
			this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isInitialised = true;
		}

		private void Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22(bool initialise)
		{
			if (this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isDone&&((!initialise)||this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised)) {
				return ;
			}
			for(int index0 = this.Nt-1; index0>=0; index0--) {
				if (index0==0) {
					this.vdouble113_B[index0] = DoublePlusOp.AAverageConditional(this.S_use_B[0], this.I_uses_F[0][1]);
				}
				if (index0>0) {
					this.vdouble119_B[index0] = DoublePlusOp.AAverageConditional(this.S_use_B[index0], this.I_uses_F[index0][1]);
				}
			}
			this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isDone = true;
			this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isInitialised = true;
		}

		private void Changed_IObs_Nt_Par()
		{
			if (this.Changed_IObs_Nt_Par_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.vdouble107[index0] = Factor.Product(this.aI, this.IObs[index0]);
				this.vdouble108[index0] = Factor.Product(this.vdouble107[index0], this.vdouble107[index0]);
				this.I_F[index0] = GaussianFromMeanAndVarianceOp.SampleAverageConditional(this.IObs[index0], this.vdouble108[index0]);
			}
			this.Changed_IObs_Nt_Par_isDone = true;
		}

		private void Changed_mQbf_Nt_vQbf()
		{
			if (this.Changed_mQbf_Nt_vQbf_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Qbf_F[index0] = GaussianFromMeanAndVarianceOp.SampleAverageConditional(this.mQbf[index0], this.vQbf[index0]);
			}
			this.Changed_mQbf_Nt_vQbf_isDone = true;
		}

		private void Changed_mQesc_Nt_vQesc()
		{
			if (this.Changed_mQesc_Nt_vQesc_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Qesc_F[index0] = GaussianFromMeanAndVarianceOp.SampleAverageConditional(this.mQesc[index0], this.vQesc[index0]);
			}
			this.Changed_mQesc_Nt_vQesc_isDone = true;
		}

		private void Changed_mQrain_Nt_vQrain()
		{
			if (this.Changed_mQrain_Nt_vQrain_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Qrain_F[index0] = GaussianFromMeanAndVarianceOp.SampleAverageConditional(this.mQrain[index0], this.vQrain[index0]);
			}
			this.Changed_mQrain_Nt_vQrain_isDone = true;
		}

		private void Changed_Nt()
		{
			if (this.Changed_Nt_isDone) {
				return ;
			}
			this.S_use_B = new DistributionStructArray<Gaussian,double>(this.Nt);
			this.S_uses_B = new Gaussian[this.Nt][];
			this.vbool15 = new bool[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.S_uses_B[index0] = new Gaussian[2];
			}
			this.vdouble113_B = new Gaussian[this.Nt];
			this.Qext_uses_F = new Gaussian[this.Nt][];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Qext_uses_F[index0] = new Gaussian[2];
			}
			this.Qext_F = new DistributionStructArray<Gaussian,double>(this.Nt);
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Qext_F[index0] = Gaussian.Uniform();
			}
			this.Qext_uses_B = new Gaussian[this.Nt][];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Qext_uses_B[index0] = new Gaussian[2];
			}
			this.vdouble99_B = new Gaussian[this.Nt];
			this.vdouble100_B = new Gaussian[this.Nt];
			this.vdouble97 = new double[this.Nt];
			this.vdouble98 = new double[this.Nt];
			this.vdouble101 = new double[this.Nt];
			this.vdouble103 = new double[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.vdouble100_B[index0] = Gaussian.Uniform();
			}
			this.I_uses_F = new Gaussian[this.Nt][];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.I_uses_F[index0] = new Gaussian[2];
			}
			this.I_uses_B = new Gaussian[this.Nt][];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.I_uses_B[index0] = new Gaussian[2];
			}
			this.I_F = new DistributionStructArray<Gaussian,double>(this.Nt);
			this.vdouble107 = new double[this.Nt];
			this.vdouble108 = new double[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.I_F[index0] = Gaussian.Uniform();
			}
			this.P_uses_F = new Gaussian[this.Nt][];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.P_uses_F[index0] = new Gaussian[2];
			}
			this.P_F = new DistributionStructArray<Gaussian,double>(this.Nt);
			this.vdouble59 = new double[this.Nt];
			this.vdouble60 = new double[this.Nt];
			this.vdouble54 = new double[this.Nt];
			this.vdouble52_reduced = default(double);
			this.vdouble56 = new double[this.Nt];
			this.vdouble57 = new double[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.P_F[index0] = Gaussian.Uniform();
			}
			this.P_uses_B = new Gaussian[this.Nt][];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.P_uses_B[index0] = new Gaussian[2];
			}
			this.vdouble111_F = new Gaussian[this.Nt];
			this.vdouble119_B = new Gaussian[this.Nt];
			this.S_uses_F = new Gaussian[this.Nt][];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.S_uses_F[index0] = new Gaussian[2];
			}
			this.S_index0_0__F = new Gaussian[this.Nt];
			this.Qesc_uses_F = new Gaussian[this.Nt][];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Qesc_uses_F[index0] = new Gaussian[2];
			}
			this.Qesc_F = new DistributionStructArray<Gaussian,double>(this.Nt);
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Qesc_F[index0] = Gaussian.Uniform();
			}
			this.Qesc_uses_B = new Gaussian[this.Nt][];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Qesc_uses_B[index0] = new Gaussian[2];
			}
			this.Q_uses_B = new Gaussian[this.Nt][];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Q_uses_B[index0] = new Gaussian[2];
			}
			this.Q_use_B = new DistributionStructArray<Gaussian,double>(this.Nt);
			this.vdouble84_B = new Gaussian[this.Nt];
			this.Qrain_uses_B = new Gaussian[this.Nt][];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Qrain_uses_B[index0] = new Gaussian[2];
			}
			this.Qbf_F = new DistributionStructArray<Gaussian,double>(this.Nt);
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Qbf_F[index0] = Gaussian.Uniform();
			}
			this.Qrain_uses_F = new Gaussian[this.Nt][];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Qrain_uses_F[index0] = new Gaussian[2];
			}
			this.Qrain_F = new DistributionStructArray<Gaussian,double>(this.Nt);
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Qrain_F[index0] = Gaussian.Uniform();
			}
			this.vdouble84_F = new Gaussian[this.Nt];
			this.Q_F = new DistributionStructArray<Gaussian,double>(this.Nt);
			this.Q_uses_F = new Gaussian[this.Nt][];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Q_uses_F[index0] = new Gaussian[2];
			}
			this.E_uses_F = new Gaussian[this.Nt][];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.E_uses_F[index0] = new Gaussian[2];
			}
			this.E_uses_B = new Gaussian[this.Nt][];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.E_uses_B[index0] = new Gaussian[2];
			}
			this.vdouble66 = new double[this.Nt];
			this.vdouble64_reduced = default(double);
			this.vdouble68 = new double[this.Nt];
			this.vdouble69 = new double[this.Nt];
			this.vdouble70 = new double[this.Nt];
			this.vdouble72 = new double[this.Nt];
			this.vdouble73 = new double[this.Nt];
			this.E_F = new DistributionStructArray<Gaussian,double>(this.Nt);
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.E_F[index0] = Gaussian.Uniform();
			}
			this.vdouble112_F = new Gaussian[this.Nt];
			this.vdouble113_F = new Gaussian[this.Nt];
			this.I_0_0__B = new Gaussian[this.Nt];
			this.vdouble117_F = new Gaussian[this.Nt];
			this.vdouble118_F = new Gaussian[this.Nt];
			this.vdouble119_F = new Gaussian[this.Nt];
			this.I_index0_0__B = new Gaussian[this.Nt];
			this.S_0_0__F = new Gaussian[this.Nt];
			this.vdouble112_B = new Gaussian[this.Nt];
			this.vdouble118_B = new Gaussian[this.Nt];
			this.Changed_Nt_isDone = true;
		}

		private void Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3(bool initialise)
		{
			if (this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isDone&&((!initialise)||this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised)) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.S_use_B[index0] = Gaussian.Uniform();
				this.S_uses_B[index0][0] = Gaussian.Uniform();
				if (index0==0) {
					this.vdouble113_B[index0] = Gaussian.Uniform();
				}
				this.Qext_uses_F[index0][0] = Gaussian.Uniform();
				this.Qext_uses_F[index0][1] = Gaussian.Uniform();
				this.Qext_uses_B[index0][1] = Gaussian.Uniform();
				this.Qext_uses_B[index0][0] = Gaussian.Uniform();
				this.vdouble99_B[index0] = Gaussian.Uniform();
				this.I_uses_F[index0][0] = Gaussian.Uniform();
				this.I_uses_F[index0][1] = Gaussian.Uniform();
				this.I_uses_B[index0][1] = Gaussian.Uniform();
				this.I_uses_B[index0][0] = Gaussian.Uniform();
				this.P_uses_F[index0][1] = Gaussian.Uniform();
				this.P_uses_B[index0][0] = Gaussian.Uniform();
				if (index0==0) {
					this.vdouble111_F[index0] = Gaussian.Uniform();
				}
				if (index0>0) {
					this.vdouble119_B[index0] = Gaussian.Uniform();
				}
				this.S_uses_F[index0][0] = Gaussian.Uniform();
				if (index0>0) {
					this.S_index0_0__F[index0] = Gaussian.Uniform();
				}
				this.Qesc_uses_F[index0][0] = Gaussian.Uniform();
				this.Qesc_uses_F[index0][1] = Gaussian.Uniform();
				this.Qesc_uses_B[index0][1] = Gaussian.Uniform();
				this.Qesc_uses_B[index0][0] = Gaussian.Uniform();
				this.Q_uses_B[index0][1] = Gaussian.Uniform();
				this.Q_uses_B[index0][0] = Gaussian.Uniform();
				this.Q_use_B[index0] = Gaussian.Uniform();
				this.vdouble84_B[index0] = Gaussian.Uniform();
				this.Qrain_uses_B[index0][1] = Gaussian.Uniform();
				this.Qrain_uses_B[index0][0] = Gaussian.Uniform();
				this.Qrain_uses_F[index0][0] = Gaussian.Uniform();
				this.Qrain_uses_F[index0][1] = Gaussian.Uniform();
				this.vdouble84_F[index0] = Gaussian.Uniform();
				this.Q_F[index0] = Gaussian.Uniform();
				this.Q_uses_F[index0][1] = Gaussian.Uniform();
				this.E_uses_F[index0][0] = Gaussian.Uniform();
				this.E_uses_F[index0][1] = Gaussian.Uniform();
				this.E_uses_B[index0][1] = Gaussian.Uniform();
				this.E_uses_B[index0][0] = Gaussian.Uniform();
				if (index0==0) {
					this.vdouble112_F[index0] = Gaussian.Uniform();
					this.vdouble113_F[index0] = Gaussian.Uniform();
					this.I_0_0__B[index0] = Gaussian.Uniform();
				}
				if (index0>0) {
					this.vdouble117_F[index0] = Gaussian.Uniform();
					this.vdouble118_F[index0] = Gaussian.Uniform();
					this.vdouble119_F[index0] = Gaussian.Uniform();
					this.I_index0_0__B[index0] = Gaussian.Uniform();
				}
				if (index0==0) {
					this.S_0_0__F[index0] = Gaussian.Uniform();
					this.vdouble112_B[index0] = Gaussian.Uniform();
				}
				if (index0>0) {
					this.vdouble118_B[index0] = Gaussian.Uniform();
				}
			}
			this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isDone = true;
			this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isInitialised = true;
		}

		private void Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23(bool initialise)
		{
			if (this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isDone&&((!initialise)||this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised)) {
				return ;
			}
			for(int index0 = this.Nt-1; index0>=0; index0--) {
				this.P_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.P_uses_B[index0], this.P_F[index0], 1, this.P_uses_F[index0][1]);
			}
			this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isDone = true;
			this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isInitialised = true;
		}

		private void Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24(bool initialise)
		{
			if (this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isDone&&((!initialise)||this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised)) {
				return ;
			}
			for(int index0 = this.Nt-1; index0>=0; index0--) {
				if (index0==0) {
					this.vdouble111_F[index0] = DoublePlusOp.SumAverageConditional(this.S0Prior, this.P_uses_F[0][1]);
				}
			}
			this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isDone = true;
			this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isInitialised = true;
		}

		private void Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13(bool initialise)
		{
			if (this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isDone&&((!initialise)||this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised)) {
				return ;
			}
			for(int index0 = this.Nt-1; index0>=0; index0--) {
				this.vdouble99_B[index0] = DoublePlusOp.AAverageConditional(this.vdouble100_B[index0], this.Qext_uses_F[index0][1]);
			}
			this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isDone = true;
			this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isInitialised = true;
		}

		private void Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15(bool initialise)
		{
			if (this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isDone&&((!initialise)||this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised)) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				if (index0==0) {
					this.S_use_B[0] = ReplicateOp_NoDivide.DefAverageConditional<Gaussian>(this.S_uses_B[0], this.S_use_B[0]);
					index0 = this.Nt-1;
					index0 = this.Nt-1;
				}
			}
			for(int index0 = this.Nt-1; index0>=0; index0--) {
				if (index0>0) {
					this.S_use_B[index0] = ReplicateOp_NoDivide.DefAverageConditional<Gaussian>(this.S_uses_B[index0], this.S_use_B[index0]);
				}
			}
			this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isDone = true;
			this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isInitialised = true;
		}

		private void Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12(bool initialise)
		{
			if (this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isDone&&((!initialise)||this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised)) {
				return ;
			}
			for(int index0 = this.Nt-1; index0>=0; index0--) {
				this.Qext_uses_F[index0][0] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qext_uses_B[index0], this.Qext_F[index0], 0, this.Qext_uses_F[index0][0]);
				this.Qext_uses_B[index0][0] = IsPositiveOp_Proper.XAverageConditional(Bernoulli.PointMass(true), this.Qext_uses_F[index0][0]);
				this.Qext_uses_F[index0][1] = ReplicateOp_NoDivide.UsesAverageConditional<Gaussian>(this.Qext_uses_B[index0], this.Qext_F[index0], 1, this.Qext_uses_F[index0][1]);
			}
			this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isDone = true;
			this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isInitialised = true;
		}

		private void Changed_Nt_Par()
		{
			if (this.Changed_Nt_Par_isDone) {
				return ;
			}
			if (this.Nt>0) {
				this.vdouble52_reduced = Factor.Difference(1.0, this.wP);
				this.vdouble64_reduced = Factor.Difference(1.0, this.wE);
			}
			this.Changed_Nt_Par_isDone = true;
		}

		private void Changed_Nt_Par_PObs1()
		{
			if (this.Changed_Nt_Par_PObs1_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.vdouble54[index0] = Factor.Product(this.vdouble52_reduced, this.PObs1[index0]);
			}
			this.Changed_Nt_Par_PObs1_isDone = true;
		}

		private void Changed_Nt_Par_PObs1_PObs2()
		{
			if (this.Changed_Nt_Par_PObs1_PObs2_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.vdouble57[index0] = Factor.Plus(this.vdouble54[index0], this.vdouble56[index0]);
			}
			this.Changed_Nt_Par_PObs1_PObs2_isDone = true;
		}

		private void Changed_Nt_Par_PObs1_PObs2_PStd()
		{
			if (this.Changed_Nt_Par_PObs1_PObs2_PStd_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.P_F[index0] = GaussianFromMeanAndVarianceOp.SampleAverageConditional(this.vdouble57[index0], this.vdouble60[index0]);
			}
			this.Changed_Nt_Par_PObs1_PObs2_PStd_isDone = true;
		}

		private void Changed_Nt_Par_PObs2()
		{
			if (this.Changed_Nt_Par_PObs2_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.vdouble56[index0] = Factor.Product(this.wP, this.PObs2[index0]);
			}
			this.Changed_Nt_Par_PObs2_isDone = true;
		}

		private void Changed_Nt_Par_PStd()
		{
			if (this.Changed_Nt_Par_PStd_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.vdouble59[index0] = Factor.Product(this.rP, this.PStd[index0]);
				this.vdouble60[index0] = Factor.Product(this.vdouble59[index0], this.vdouble59[index0]);
			}
			this.Changed_Nt_Par_PStd_isDone = true;
		}

		private void Changed_Nt_Par_QGauge_QObs_QObsVar()
		{
			if (this.Changed_Nt_Par_QGauge_QObs_QObsVar_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.vdouble100_B[index0] = GaussianFromMeanAndVarianceOp.MeanAverageConditional(this.QGauge[index0], this.vdouble103[index0]);
			}
			this.Changed_Nt_Par_QGauge_QObs_QObsVar_isDone = true;
		}

		private void Changed_Nt_Par_QObs()
		{
			if (this.Changed_Nt_Par_QObs_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.vdouble97[index0] = Factor.Product(this.aQ, this.QObs[index0]);
				this.vdouble98[index0] = Factor.Plus(this.vdouble97[index0], this.bQ);
				this.vdouble101[index0] = Factor.Product(this.vdouble98[index0], this.vdouble98[index0]);
			}
			this.Changed_Nt_Par_QObs_isDone = true;
		}

		private void Changed_Nt_Par_QObs_QObsVar()
		{
			if (this.Changed_Nt_Par_QObs_QObsVar_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.vdouble103[index0] = Factor.Plus(this.vdouble101[index0], this.QObsVar[index0]);
			}
			this.Changed_Nt_Par_QObs_QObsVar_isDone = true;
		}

		private void Changed_Nt_Par_SObs()
		{
			if (this.Changed_Nt_Par_SObs_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				if (!this.vbool15[index0]) {
					this.vdouble131[index0] = Factor.Product(this.SStd, this.SStd);
					this.vdouble125[index0] = Factor.Difference(this.vdouble124[index0], this.Delta);
					this.vdouble127[index0] = Factor.Product(6.2831853071795862, this.vdouble125[index0]);
					this.vdouble128[index0] = Math.Sin(this.vdouble127[index0]);
					this.vdouble129[index0] = Factor.Product(this.A, this.vdouble128[index0]);
					this.vdouble130_B[index0] = GaussianFromMeanAndVarianceOp.MeanAverageConditional(this.SObs[index0], this.vdouble131[index0]);
					this.S_index0_1__B[index0] = DoublePlusOp.AAverageConditional(this.vdouble130_B[index0], this.vdouble129[index0]);
					this.S_uses_B[index0][1] = ArrayHelper.SetTo<Gaussian>(this.S_uses_B[index0][1], this.S_index0_1__B[index0]);
				}
			}
			this.Changed_Nt_Par_SObs_isDone = true;
		}

		private void Changed_Nt_SObs()
		{
			if (this.Changed_Nt_SObs_isDone) {
				return ;
			}
			this.S_index0_1__B = new Gaussian[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.vbool15[index0] = double.IsNaN(this.SObs[index0]);
			}
			this.vdouble130_B = new Gaussian[this.Nt];
			this.vdouble131 = new double[this.Nt];
			double[] vdouble122 = new double[this.Nt];
			this.vdouble124 = new double[this.Nt];
			this.vdouble125 = new double[this.Nt];
			this.vdouble128 = new double[this.Nt];
			this.vdouble127 = new double[this.Nt];
			this.vdouble129 = new double[this.Nt];
			for(int index0 = 0; index0<this.Nt; index0++) {
				if (!this.vbool15[index0]) {
					vdouble122[index0] = Factor.Double(index0);
					this.vdouble124[index0] = Factor.Ratio(vdouble122[index0], 12.0);
				}
				this.S_uses_B[index0][1] = Gaussian.Uniform();
				if (!this.vbool15[index0]) {
					this.vdouble130_B[index0] = Gaussian.Uniform();
					this.S_index0_1__B[index0] = Gaussian.Uniform();
				}
			}
			this.Changed_Nt_SObs_isDone = true;
		}

		private void Changed_Nt_vQext()
		{
			if (this.Changed_Nt_vQext_isDone) {
				return ;
			}
			for(int index0 = 0; index0<this.Nt; index0++) {
				this.Qext_F[index0] = GaussianFromMeanAndVarianceOp.SampleAverageConditional(0.0, this.vQext[index0]);
			}
			this.Changed_Nt_vQext_isDone = true;
		}

		private void Changed_Par()
		{
			if (this.Changed_Par_isDone) {
				return ;
			}
			this.vdouble10 = Collection.GetItem<double>(this.Par, 5);
			this.SStd = Math.Exp(this.vdouble10);
			this.vdouble8 = Collection.GetItem<double>(this.Par, 4);
			this.Delta = MMath.Logistic(this.vdouble8);
			this.vdouble6 = Collection.GetItem<double>(this.Par, 3);
			this.A = Math.Exp(this.vdouble6);
			this.vdouble12 = Collection.GetItem<double>(this.Par, 6);
			this.aQ = Math.Exp(this.vdouble12);
			this.vdouble14 = Collection.GetItem<double>(this.Par, 7);
			this.bQ = Math.Exp(this.vdouble14);
			this.vdouble20 = Collection.GetItem<double>(this.Par, 10);
			this.aI = Math.Exp(this.vdouble20);
			this.vdouble18 = Collection.GetItem<double>(this.Par, 9);
			this.rP = MMath.Logistic(this.vdouble18);
			this.vdouble16 = Collection.GetItem<double>(this.Par, 8);
			this.wP = MMath.Logistic(this.vdouble16);
			this.vdouble0 = Collection.GetItem<double>(this.Par, 0);
			this.wE = MMath.Logistic(this.vdouble0);
			this.vdouble2 = Collection.GetItem<double>(this.Par, 1);
			this.fE = Math.Exp(this.vdouble2);
			this.vdouble4 = Collection.GetItem<double>(this.Par, 2);
			this.rE = MMath.Logistic(this.vdouble4);
			this.wE_marginal_F = Beta.Uniform();
			this.wE_marginal_F = DerivedVariableOp.MarginalAverageConditional<Beta,double>(this.wE, this.wE_marginal_F);
			this.fE_marginal_F = Gamma.Uniform();
			this.fE_marginal_F = DerivedVariableOp.MarginalAverageConditional<Gamma,double>(this.fE, this.fE_marginal_F);
			this.rE_marginal_F = Beta.Uniform();
			this.rE_marginal_F = DerivedVariableOp.MarginalAverageConditional<Beta,double>(this.rE, this.rE_marginal_F);
			this.A_marginal_F = Gamma.Uniform();
			this.A_marginal_F = DerivedVariableOp.MarginalAverageConditional<Gamma,double>(this.A, this.A_marginal_F);
			this.Delta_marginal_F = Beta.Uniform();
			this.Delta_marginal_F = DerivedVariableOp.MarginalAverageConditional<Beta,double>(this.Delta, this.Delta_marginal_F);
			this.SStd_marginal_F = Gamma.Uniform();
			this.SStd_marginal_F = DerivedVariableOp.MarginalAverageConditional<Gamma,double>(this.SStd, this.SStd_marginal_F);
			this.aQ_marginal_F = Gamma.Uniform();
			this.aQ_marginal_F = DerivedVariableOp.MarginalAverageConditional<Gamma,double>(this.aQ, this.aQ_marginal_F);
			this.bQ_marginal_F = Gamma.Uniform();
			this.bQ_marginal_F = DerivedVariableOp.MarginalAverageConditional<Gamma,double>(this.bQ, this.bQ_marginal_F);
			this.wP_marginal_F = Beta.Uniform();
			this.wP_marginal_F = DerivedVariableOp.MarginalAverageConditional<Beta,double>(this.wP, this.wP_marginal_F);
			this.rP_marginal_F = Beta.Uniform();
			this.rP_marginal_F = DerivedVariableOp.MarginalAverageConditional<Beta,double>(this.rP, this.rP_marginal_F);
			this.aI_marginal_F = Gamma.Uniform();
			this.aI_marginal_F = DerivedVariableOp.MarginalAverageConditional<Gamma,double>(this.aI, this.aI_marginal_F);
			this.Changed_Par_isDone = true;
		}

		private void Constant()
		{
			if (this.Constant_isDone) {
				return ;
			}
			this.Constant_isDone = true;
		}

		public Beta DeltaMarginal()
		{
			return this.Delta_marginal_F;
		}

		public DistributionStructArray<Gaussian,double> EMarginal()
		{
			return this.E_marginal_F;
		}

		public Bernoulli EvidenceMarginal()
		{
			return this.evidence_marginal_F;
		}

		private void Execute(int numberOfIterations, bool initialise)
		{
			if (numberOfIterations!=this.numberOfIterationsDone) {
				if (numberOfIterations<this.numberOfIterationsDone) {
					this.numberOfIterationsDone = 0;
					this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3_isDone = false;
					this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23_isDone = false;
					this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24_isDone = false;
					this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15_isDone = false;
					this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33_isDone = false;
					this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14_isDone = false;
					this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22_isDone = false;
					this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12_isDone = false;
					this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13_isDone = false;
				}
				this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0_isDone = false;
			}
			this.Constant();
			this.Changed_Par();
			this.Changed_Nt();
			this.Changed_EStd_Nt_Par();
			this.Changed_EObs2_Nt_Par();
			this.Changed_mQrain_Nt_vQrain();
			this.Changed_mQbf_Nt_vQbf();
			this.Changed_mQesc_Nt_vQesc();
			this.Changed_Nt_Par_PStd();
			this.Changed_Nt_Par_PObs2();
			this.Changed_Nt_Par();
			this.Changed_EObs1_Nt_Par();
			this.Changed_EObs1_EObs2_Nt_Par();
			this.Changed_EObs1_EObs2_EStd_Nt_Par();
			this.Changed_Nt_Par_PObs1();
			this.Changed_Nt_Par_PObs1_PObs2();
			this.Changed_Nt_Par_PObs1_PObs2_PStd();
			this.Changed_IObs_Nt_Par();
			this.Changed_Nt_Par_QObs();
			this.Changed_Nt_Par_QObs_QObsVar();
			this.Changed_Nt_Par_QGauge_QObs_QObsVar();
			this.Changed_Nt_vQext();
			this.Changed_Nt_SObs();
			this.Changed_Nt_Par_SObs();
			this.Changed_Nt_numberOfIterationsDecreased_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPrior_POb3(initialise);
			this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQ23(initialise);
			this.Changed_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_S0Prior_Init_EObs1_EObs2_EStd_IObs_mQbf_24(initialise);
			this.Changed_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_ParPrio15(initialise);
			this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterationsDecreased_Par_PObs1_PObs2_PStd_33(initialise);
			this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrior_POb14(initialise);
			this.Changed_IObs_Nt_numberOfIterationsDecreased_Par_SObs_Init_EObs1_EObs2_EStd_mQbf_mQesc_mQrain_ParPrio22(initialise);
			this.Changed_Nt_numberOfIterationsDecreased_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Par_ParPri12(initialise);
			this.Changed_Nt_numberOfIterationsDecreased_Par_QGauge_QObs_QObsVar_vQext_Init_EObs1_EObs2_EStd_IObs_mQbf13(initialise);
			this.Changed_EObs1_EObs2_EStd_IObs_mQbf_mQesc_mQrain_Nt_numberOfIterations_Par_ParPrior_PObs1_PObs2_PStd_0(numberOfIterations);
			this.numberOfIterationsDone = numberOfIterations;
		}

		public void Execute(int numberOfIterations)
		{
			this.Execute(numberOfIterations, true);
		}

		public Gamma FEMarginal()
		{
			return this.fE_marginal_F;
		}

		public object GetObservedValue(string variableName)
		{
			if (variableName=="Nt") {
				return this.Nt;
			}
			if (variableName=="ParPrior") {
				return this.ParPrior;
			}
			if (variableName=="Par") {
				return this.Par;
			}
			if (variableName=="PObs1") {
				return this.PObs1;
			}
			if (variableName=="PObs2") {
				return this.PObs2;
			}
			if (variableName=="PStd") {
				return this.PStd;
			}
			if (variableName=="EStd") {
				return this.EStd;
			}
			if (variableName=="EObs1") {
				return this.EObs1;
			}
			if (variableName=="EObs2") {
				return this.EObs2;
			}
			if (variableName=="QObs") {
				return this.QObs;
			}
			if (variableName=="QObsVar") {
				return this.QObsVar;
			}
			if (variableName=="mQrain") {
				return this.mQrain;
			}
			if (variableName=="vQrain") {
				return this.vQrain;
			}
			if (variableName=="mQbf") {
				return this.mQbf;
			}
			if (variableName=="vQbf") {
				return this.vQbf;
			}
			if (variableName=="mQesc") {
				return this.mQesc;
			}
			if (variableName=="vQesc") {
				return this.vQesc;
			}
			if (variableName=="vQext") {
				return this.vQext;
			}
			if (variableName=="QFix") {
				return this.QFix;
			}
			if (variableName=="IObs") {
				return this.IObs;
			}
			if (variableName=="SObs") {
				return this.SObs;
			}
			if (variableName=="S0Prior") {
				return this.S0Prior;
			}
			if (variableName=="QGauge") {
				return this.QGauge;
			}
			throw new ArgumentException("Not an observed variable name: "+variableName);
		}

		public DistributionStructArray<Gaussian,double> IMarginal()
		{
			return this.I_marginal_F;
		}

		public object Marginal(string variableName)
		{
			if (variableName=="wE") {
				return this.WEMarginal();
			}
			if (variableName=="fE") {
				return this.FEMarginal();
			}
			if (variableName=="rE") {
				return this.REMarginal();
			}
			if (variableName=="A") {
				return this.AMarginal();
			}
			if (variableName=="Delta") {
				return this.DeltaMarginal();
			}
			if (variableName=="SStd") {
				return this.SStdMarginal();
			}
			if (variableName=="aQ") {
				return this.AQMarginal();
			}
			if (variableName=="bQ") {
				return this.BQMarginal();
			}
			if (variableName=="wP") {
				return this.WPMarginal();
			}
			if (variableName=="rP") {
				return this.RPMarginal();
			}
			if (variableName=="aI") {
				return this.AIMarginal();
			}
			if (variableName=="evidence") {
				return this.EvidenceMarginal();
			}
			if (variableName=="P") {
				return this.PMarginal();
			}
			if (variableName=="E") {
				return this.EMarginal();
			}
			if (variableName=="Q") {
				return this.QMarginal();
			}
			if (variableName=="I") {
				return this.IMarginal();
			}
			if (variableName=="S") {
				return this.SMarginal();
			}
			if (variableName=="Qrain") {
				return this.QrainMarginal();
			}
			if (variableName=="Qbf") {
				return this.QbfMarginal();
			}
			if (variableName=="Qesc") {
				return this.QescMarginal();
			}
			if (variableName=="Qext") {
				return this.QextMarginal();
			}
			if (variableName=="S0") {
				return this.S0Marginal();
			}
			throw new ArgumentException("This class was not built to infer "+variableName);
		}

		public T Marginal<T>(string variableName)
		{
			return Distribution.ChangeType<T>(this.Marginal(variableName));
		}

		public object Marginal(string variableName, string query)
		{
			if (query=="Marginal") {
				return this.Marginal(variableName);
			}
			throw new ArgumentException(((("This class was not built to infer \'"+variableName)+"\' with query \'")+query)+"\'");
		}

		public T Marginal<T>(string variableName, string query)
		{
			return Distribution.ChangeType<T>(this.Marginal(variableName, query));
		}

		private void OnProgressChanged(ProgressChangedEventArgs e)
		{
			EventHandler<ProgressChangedEventArgs> handler = this.ProgressChanged;
			if (handler!=null) {
				handler(this, e);
			}
		}

		public DistributionStructArray<Gaussian,double> PMarginal()
		{
			return this.P_marginal_F;
		}

		public DistributionStructArray<Gaussian,double> QbfMarginal()
		{
			return this.Qbf_marginal_F;
		}

		public DistributionStructArray<Gaussian,double> QescMarginal()
		{
			return this.Qesc_marginal_F;
		}

		public DistributionStructArray<Gaussian,double> QextMarginal()
		{
			return this.Qext_marginal_F;
		}

		public DistributionStructArray<Gaussian,double> QMarginal()
		{
			return this.Q_marginal_F;
		}

		public DistributionStructArray<Gaussian,double> QrainMarginal()
		{
			return this.Qrain_marginal_F;
		}

		public Beta REMarginal()
		{
			return this.rE_marginal_F;
		}

		public void Reset()
		{
			this.Execute(0);
		}

		public Beta RPMarginal()
		{
			return this.rP_marginal_F;
		}

		public Gaussian S0Marginal()
		{
			return this.S0_marginal_F;
		}

		public void SetObservedValue(string variableName, object value)
		{
			if (variableName=="Nt") {
				this.Nt = (int)value;
				return ;
			}
			if (variableName=="ParPrior") {
				this.ParPrior = (VectorGaussian)value;
				return ;
			}
			if (variableName=="Par") {
				this.Par = (Vector)value;
				return ;
			}
			if (variableName=="PObs1") {
				this.PObs1 = (double[])value;
				return ;
			}
			if (variableName=="PObs2") {
				this.PObs2 = (double[])value;
				return ;
			}
			if (variableName=="PStd") {
				this.PStd = (double[])value;
				return ;
			}
			if (variableName=="EStd") {
				this.EStd = (double[])value;
				return ;
			}
			if (variableName=="EObs1") {
				this.EObs1 = (double[])value;
				return ;
			}
			if (variableName=="EObs2") {
				this.EObs2 = (double[])value;
				return ;
			}
			if (variableName=="QObs") {
				this.QObs = (double[])value;
				return ;
			}
			if (variableName=="QObsVar") {
				this.QObsVar = (double[])value;
				return ;
			}
			if (variableName=="mQrain") {
				this.mQrain = (double[])value;
				return ;
			}
			if (variableName=="vQrain") {
				this.vQrain = (double[])value;
				return ;
			}
			if (variableName=="mQbf") {
				this.mQbf = (double[])value;
				return ;
			}
			if (variableName=="vQbf") {
				this.vQbf = (double[])value;
				return ;
			}
			if (variableName=="mQesc") {
				this.mQesc = (double[])value;
				return ;
			}
			if (variableName=="vQesc") {
				this.vQesc = (double[])value;
				return ;
			}
			if (variableName=="vQext") {
				this.vQext = (double[])value;
				return ;
			}
			if (variableName=="QFix") {
				this.QFix = (double[])value;
				return ;
			}
			if (variableName=="IObs") {
				this.IObs = (double[])value;
				return ;
			}
			if (variableName=="SObs") {
				this.SObs = (double[])value;
				return ;
			}
			if (variableName=="S0Prior") {
				this.S0Prior = (Gaussian)value;
				return ;
			}
			if (variableName=="QGauge") {
				this.QGauge = (double[])value;
				return ;
			}
			throw new ArgumentException("Not an observed variable name: "+variableName);
		}

		public DistributionStructArray<Gaussian,double> SMarginal()
		{
			return this.S_marginal_F;
		}

		public Gamma SStdMarginal()
		{
			return this.SStd_marginal_F;
		}

		public void Update(int additionalIterations)
		{
			this.Execute(checked(this.numberOfIterationsDone+additionalIterations), false);
		}

		public Beta WEMarginal()
		{
			return this.wE_marginal_F;
		}

		public Beta WPMarginal()
		{
			return this.wP_marginal_F;
		}

		#endregion

		#region Events
		public event EventHandler<ProgressChangedEventArgs> ProgressChanged;
		#endregion

	}

}
