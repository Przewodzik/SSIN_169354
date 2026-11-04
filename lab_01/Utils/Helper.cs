namespace lab_01.Utils;


public static class Helper
{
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

    public static void UpdateCenters(List<double[]> samples, int[] u, List<double[]> V)
    {
        int n = samples[0].Length;              

        for (int j = 0; j < V.Count; j++)
        {
            var newCenter = new double[n];
            
            int samplesInGroup = u.Count(s => s == j);

            if (samplesInGroup == 0)
            {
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

            V[j] = newCenter;
        }
    }

}