namespace Grouping.Utils;

using Grouping.Classes;

public static class Algorithms
{
    public static List<IterationState> KMeans(
        int m, 
        int iters, 
        List<double[]> samples, 
        Random random,
        Func<double[], double[], double> distance
    )
    {
        List<IterationState> result = [];

        // Wylosowanie środków próbek
        var V = Helper.InitializeCenters(samples, m, random);

        //Lista przechowująca przypisania do grup
        var u = Helper.AssignToGroups(samples, V, distance);

        //Iteracja 0 przed rozpoczęciem algorytmu
        result.Add(new IterationState(0, u, V, samples));


        for (var i = 0; i < iters; i++)
        {
            //Przypisanie próbek do odpowiednich grup
            u = Helper.AssignToGroups(samples, V, distance);

            //Aktualizacja środków
            V = Helper.UpdateCenters(samples, u, V);

            result.Add(new IterationState(i + 1, u, V, samples));
        }

        return result;
    }

    public static List<FcmIterationState> FuzzyCMeans
    (
        int iters,
        Func<double[], double[], double> distance,
        int m,
        List<double[]> samples,
        Random random,
        double fcm_m = 2,
        double threshold = 0.6
    )
    {
        List<FcmIterationState> result = [];

        //Liczba próbek
        int M = samples.Count;

        //Liczba artybutów
        int n = samples[0].Length;

        //1.1 + 1.3 Odległość próbek i ich inicjalizacja
        var D = Helper.InitializeDistances(m, M, random);

        //1.1 + 1.4 Przynależność próbek
        var U = Helper.CalculateMemberships(D, fcm_m, m, M);

        //1.2 + 1.5 Środki grup
        var V = Helper.CalculateCenters(m, n, M, samples, fcm_m, U);

        //Iteracja 0 po inicjalizacji
        result.Add(new FcmIterationState(0, U, V, samples, threshold));

        for (int iter = 0; iter < iters; iter++)
        {
           D = Helper.CalculateDistances(samples, V, m, M, n, distance);

           U = Helper.CalculateMemberships(D, fcm_m, m, M);

           Helper.ValidateMemberships(U, m, M);

           V = Helper.CalculateCenters(m, n, M, samples, fcm_m, U);

           result.Add(new FcmIterationState(iter + 1, U, V, samples, threshold));
        }

        return result;
    }


}