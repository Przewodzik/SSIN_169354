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

}