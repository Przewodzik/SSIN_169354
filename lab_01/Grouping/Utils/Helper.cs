using System.Globalization;

namespace Grouping.Utils;


public static class Helper
{
    //Metoda do wczytywania danych
    public static List<double[]> LoadData(string path)
    {
        string[] lines = File.ReadAllLines(path);
        var samples = new List<double[]>();

        foreach(string line in lines)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                var values = line.Split(',').Select(x => double.Parse(x, CultureInfo.InvariantCulture)).ToArray();
                samples.Add(values);
            }
        }

        return samples;
    }

    //Metoda do wylosowania m środków
    public static List<double[]> InitializeCenters(List<double[]> samples, int m, Random random)
    {

        if (m > samples.Count)
        {
            throw new ArgumentOutOfRangeException("m","Nie ma wystarczająco próbek dla tego parametru m");    
        }

        var V = new List<double[]>();
        var chosenProbes = new HashSet<int>();

        while (V.Count < m)
        {
            var probeIdx = random.Next(0, samples.Count);

            if (!chosenProbes.Contains(probeIdx))
            {
                V.Add(samples[probeIdx].ToArray());
                chosenProbes.Add(probeIdx);
            }
        }

        return V;
    }

    public static int[] AssignToGroups(
        List<double[]> samples,
        List<double[]> V,
        Func<double[], double[], double> distance
    )
    {
        //Lista przypisań do grup
        int[] u = new int[samples.Count];

        for (int s = 0; s < samples.Count; s++)
        {
            double shortestDistance = double.PositiveInfinity;
            int bestIdx = 0;

            for (int j = 0; j < V.Count; j++)
            {
                var distanceBetween = distance(V[j], samples[s]);

                if (distanceBetween < shortestDistance)
                {
                    shortestDistance = distanceBetween;
                    bestIdx = j;
                }
            }
            u[s] = bestIdx;
        }

        return u;
    }

    public static List<double[]> UpdateCenters(List<double[]> samples, int[] u, List<double[]> V)
    {
        int n = samples[0].Length;

        //Nowa lista środków
        var newV = new List<double[]>();

        for (int j = 0; j < V.Count; j++)
        {
            var newCenter = new double[n];

            int samplesInGroup = u.Count(s => s == j);

            //Pusta grupa zachowuje swój poprzedni środek
            if (samplesInGroup == 0)
            {
                newV.Add(V[j]);
                continue;
            }

            for (int i = 0; i < n; i++)
            {
                double sum = 0;

                for (var k = 0; k < samples.Count; k++)
                {
                    if (u[k] == j)
                    {
                        sum += samples[k][i];
                    }
                }

                var newCenterValue = sum / samplesInGroup;

                newCenter[i] = newCenterValue;

            }

            newV.Add(newCenter);
        }

        return newV;
    }

    //Metody pod fuzzy means

    //1.3 + 1.1
    public static double[,] InitializeDistances
    (
        int m, 
        int M, 
        Random random
    )
    {
        var D = new double[m, M];

        for (int j = 0; j < m; j++)
        {
            for (int s = 0; s < M; s++)
            {
                D[j,s] = random.NextDouble() + 0.1;
            }
        }

        return D;
    }

    //1.4 + 1.1
    public static double[,] CalculateMemberships(
        double[,] D, 
        double fcm_m, 
        int m, 
        int M
    )
    {
        //1.1 Przynależność próbek
        var U = new double[m, M];

        for (int s = 0; s < M; s++)
        {
            double sum = 0;

            for (int j = 0; j < m; j++)
            {
                sum += Math.Pow(D[j,s], 1 / (1 - fcm_m));
            }

            for (int j = 0; j < m; j++)
            {
                U[j,s] = Math.Pow(D[j,s], 1 / (1 - fcm_m)) / sum;
            }
        }

        return U;
    }

    //1.5 + 1.2
    public static double[,] CalculateCenters
    (
        int m, 
        int n,
        int M,
        List<double[]> x,
        double fcm_m,
        double[,] U
    )
    {
        var V = new double[m, n];

        for (int j = 0; j < m; j++)
        {
            for (int i = 0; i < n; i++)
            {
                double numeratorSum = 0;
                double denominatorSum = 0;
                
                for (int s = 0; s < M; s++)
                {
                    numeratorSum += Math.Pow(U[j,s],fcm_m) * x[s][i];
                    denominatorSum += Math.Pow(U[j,s], fcm_m);
                }

                V[j,i] = numeratorSum / denominatorSum;
            }

        }


        return V;
    }

    //2.1
    public static double [,] CalculateDistances
    (
        List<double[]> x, 
        double[,] V, 
        int m,
        int M,
        int n,
        Func<double[], double[], double> distance
    )
    {
        
        var newD = new double[m, M];

        for (int j = 0; j < m; j++)
        {
            var center  = new double[n];

            for (int i = 0; i < n; i++)
            {
                center[i] = V[j, i];
            } 

            for (int s = 0; s < M; s++)
            {
                newD[j,s] = Math.Max(Math.Pow(distance(x[s], center ), 2), 1e-5);
            }
        }

        return newD;

    }


    //2.4
    public static void ValidateMemberships(
        double[,] U, 
        int m , 
        int M
    )
    {
        for (int j = 0; j < m; j++)
        {
            for (int s = 0; s < M; s++)
            {
                if (double.IsNaN(U[j, s]))
                {
                    throw new InvalidOperationException("Przynależność U zawiera wartości nieoznaczone");
                }
            }
        }
    }


}