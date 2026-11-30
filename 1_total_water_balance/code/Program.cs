using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;

using Microsoft.ML.Probabilistic.Math;
using Microsoft.ML.Probabilistic.Distributions;
using Microsoft.ML.Probabilistic.Utilities;

namespace WaterBalanceDataFusion;

class Program
{
    static void Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

        Rand.Restart(22);

        if (args.Length > 0 && args[0] == "--generate") { WaterBalanceDataFusion_EP.GenerateCode(); Console.WriteLine("generated"); return; }

         if (args.Length == 0) throw new ArgumentException("Missing basin data folder: dotnet run <basinFolder>");
        string basinFolder = Path.EndsInDirectorySeparator(args[0]) ? args[0] : $"{args[0]}{Path.DirectorySeparatorChar}";

        InferWaterBalance(basinFolder);
    }

    private static void InferWaterBalance(string basinFolder)
    {
        LoadData(basinFolder, out double[][] PObs, out double[] PStd, out double[] EStd, out double[][] EObs, out double[] QObs, out double[][] SObs, out double[] IObs);

        var qEst = Util.ArrayInit(12, m => new MeanVarianceAccumulator());
        for (int t = 0; t < QObs.Length; t++)
        {
            int m = t % 12;
            if (!double.IsNaN(QObs[t])) qEst[m].Add(QObs[t]);
        }

        var QObsVar = new double[QObs.Length];
        var qVarFile = File.ReadAllLines($"{basinFolder}fileNames.txt")
                           .Select(l => l.Split(new[] { '\t', ' ', ',' }, StringSplitOptions.RemoveEmptyEntries))
                           .FirstOrDefault(v => v.Length > 1 && v[0] == "QObsVar");
        if (qVarFile != null)
        {
            var extra = File.ReadAllLines($"{basinFolder}{qVarFile[1]}").Select(double.Parse).ToArray();
            for (int t = 0; t < QObs.Length; t++) QObsVar[t] = extra[t];
            Console.WriteLine($"QObsVar read from {qVarFile[1]}: mean {extra.Average():F3} (mm/month)^2");
        }
        for (int t = 0; t < QObs.Length; t++)
        {
            if (double.IsNaN(QObs[t]))
            {
                int m = t % 12;
                QObs[t] = qEst[m].Mean;
                QObsVar[t] = qEst[m].Count == 0 ? double.PositiveInfinity : qEst[m].Variance;
            }
        }

        var qpFile = File.ReadAllLines($"{basinFolder}fileNames.txt")
                         .Select(l => l.Split(new[] { '\t', ' ', ',' }, StringSplitOptions.RemoveEmptyEntries))
                         .First(v => v.Length > 1 && v[0] == "QPriors");
        var qp = File.ReadAllLines($"{basinFolder}{qpFile[1]}").Skip(1).Select(l => l.Split(',').Select(double.Parse).ToArray()).ToArray();
        if (qp.Length != QObs.Length) throw new InvalidDataException($"QPriors has {qp.Length} rows, QObs {QObs.Length}");
        double[] col(int k) => qp.Select(r => r[k]).ToArray();
        double[] sq(double[] x) => x.Select(v => v * v).ToArray();
        //refer to Eq. S15 in the Supplementary Material
        for (int t = 0; t < QObs.Length; t++) QObsVar[t] += qp[t][8];
        Console.WriteLine($"QPriors read from {qpFile[1]}: Qrain {col(0).Sum() / (QObs.Length / 12.0):F1}, Qbf {col(2).Sum() / (QObs.Length / 12.0):F1}, Qesc {col(4).Sum() / (QObs.Length / 12.0):F1}, QFix {col(7).Sum() / (QObs.Length / 12.0):F1} mm/yr (prior means)");

        static Gaussian FlatLogitnormal() => new Gaussian(0, 1.4 * 1.4);
        static Gaussian LognormalFromModeAndCV(double mode, double cv)
        {
            double m = Math.Log(mode);
            double v = MMath.Log1Plus(cv * cv);
            return Gaussian.FromMeanAndVariance(m, v) * Gaussian.FromNatural(1, 0);
        }
        var parPrior = new[]
        {
            FlatLogitnormal(),
            LognormalFromModeAndCV(1, 1e-2),
            FlatLogitnormal(),
            LognormalFromModeAndCV(30, 2),
            FlatLogitnormal(),
            LognormalFromModeAndCV(10, 2),
            LognormalFromModeAndCV(0.1, 0.01),
            LognormalFromModeAndCV(0.001, 0.01),
            FlatLogitnormal(),
            FlatLogitnormal(),
            LognormalFromModeAndCV(0.25, 0.01)
        };
        var priorMean = Vector.Zero(parPrior.Length);
        var priorVariance = new PositiveDefiniteMatrix(parPrior.Length, parPrior.Length);
        for (int i = 0; i < parPrior.Length; i++)
        {
            priorMean[i] = parPrior[i].GetMean();
            priorVariance[i, i] = parPrior[i].GetVariance();
        }

        var wb = new WaterBalanceDataFusion_EP
        {
            Nt = PObs[0].Length,
            PObs1 = PObs[0],
            PObs2 = PObs[1],
            PStd = PStd,
            EStd = EStd, 
            EObs1 = EObs[0],
            EObs2 = EObs[1],
            QObs = QObs,
            QGauge = QObs,
            mQrain = col(0), vQrain = sq(col(1)),
            mQbf = col(2), vQbf = sq(col(3)),
            mQesc = col(4), vQesc = sq(col(5)),
            vQext = sq(col(6)),
            QFix = col(7),
            IObs = IObs,
            QObsVar = QObsVar,
            SObs = SObs[0],
            S0Prior = Gaussian.FromMeanAndVariance(0, 200 * 200),
            ParPrior = VectorGaussian.FromMeanAndVariance(priorMean, priorVariance)
        };
        double maxLogPosterior = wb.InferMCMC();
        Console.WriteLine($"maxLogPosterior = {maxLogPosterior}");

        WriteResult($"{basinFolder}resultsP.out", wb.PMarginal());
        WriteResult($"{basinFolder}resultsE.out", wb.EMarginal());
        WriteResult($"{basinFolder}resultsQ.out", wb.QMarginal());
        WriteResult($"{basinFolder}resultsQrain.out", wb.QrainMarginal());
        WriteResult($"{basinFolder}resultsQbf.out", wb.QbfMarginal());
        WriteResult($"{basinFolder}resultsQesc.out", wb.QescMarginal());
        WriteResult($"{basinFolder}resultsQext.out", wb.QextMarginal());
        WriteResult($"{basinFolder}resultsI.out", wb.IMarginal());
        WriteResult($"{basinFolder}resultsS.out", wb.SMarginal());
        WriteResult($"{basinFolder}resultsS0.out", new[] { wb.S0_marginal_F });
        WriteResult($"{basinFolder}resultsPar.out", new object[] { wb.wE_marginal_F, wb.fE_marginal_F, wb.rE_marginal_F, wb.A_marginal_F, wb.Delta_marginal_F,
                                                                   wb.SStd_marginal_F, wb.aQ_marginal_F, wb.bQ_marginal_F, wb.wP_marginal_F, wb.rP_marginal_F, 
                                                                   wb.aI_marginal_F }); 
    }

    private static void WriteResult<T>(string fileName, IEnumerable<T> items)
    {
        using var file = new StreamWriter(fileName);
        foreach (var item in items) file.WriteLine(item.ToString());
    }

    private static void LoadData(string basinFolder, out double[][] P, out double[] PStd,out double[] EStd, out double[][] E, out double[] Q, out double[][] S, out double[] I)
    {
        var fileNames = new Dictionary<string, string>();
        using (StreamReader file = new($"{basinFolder}fileNames.txt"))
        {
            char[] delim = ['\t', ' ', ','];
            while (!file.EndOfStream)
            {
                var line = file.ReadLine();
                var values = line.Split(delim, StringSplitOptions.RemoveEmptyEntries);
                fileNames.Add(values[0], values[1]);
            }
        }

        I = File.ReadAllLines($"{basinFolder}{fileNames["IObs"]}").Select(double.Parse).ToArray();
        Q = File.ReadAllLines($"{basinFolder}{fileNames["QObs"]}").Select(double.Parse).ToArray();
        P = new double[2][];
        P[0] = File.ReadAllLines($"{basinFolder}{fileNames["PObs1"]}").Select(double.Parse).ToArray();
        P[1] = File.ReadAllLines($"{basinFolder}{fileNames["PObs2"]}").Select(double.Parse).ToArray();
        PStd = File.ReadAllLines($"{basinFolder}{fileNames["PStd"]}").Select(double.Parse).ToArray();
        EStd = File.ReadAllLines($"{basinFolder}{fileNames["EStd"]}").Select(double.Parse).ToArray();
        E = new double[2][];
        E[0] = File.ReadAllLines($"{basinFolder}{fileNames["EObs1"]}").Select(double.Parse).ToArray();
        E[1] = File.ReadAllLines($"{basinFolder}{fileNames["EObs2"]}").Select(double.Parse).ToArray();
        S = new double[1][];
        S[0] = File.ReadAllLines($"{basinFolder}{fileNames["SObs"]}").Select(double.Parse).ToArray();

        for (int t = 0; t < P[0].Length; t++)
        {
            if (Q[t] < 0) Q[t] = double.NaN;
            if (P[0][t] < 0) P[0][t] = double.NaN;
            if (P[1][t] < 0) P[1][t] = double.NaN;
            if (PStd[t] < 0) PStd[t] = double.NaN;
            if (EStd[t] < 0) EStd[t] = double.NaN;
            if (E[0][t] < 0) E[0][t] = double.NaN;
            if (E[1][t] < 0) E[1][t] = double.NaN;
            if (S[0][t] == -99999) S[0][t] = double.NaN;
            if (I[t] == 0) I[t] = 1e-6;
        }
    }
}