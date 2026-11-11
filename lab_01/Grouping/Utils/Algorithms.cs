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
}