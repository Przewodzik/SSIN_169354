using lab_02.Utils;

namespace lab_02.Classes;

public class MuPlusLambdaState
{
    public int iteration;
    public double[,] pula_rodzicielska;
    public double[] oceny;
    public int najlepszy_osobnik;

    public MuPlusLambdaState(int iteration, double[,] pula_rodzicielska)
    {
        this.iteration = iteration;

        //Kopia, bo algorytm dalej zmienia tablicę
        this.pula_rodzicielska = (double[,])pula_rodzicielska.Clone();

        //Oceny osobników i najlepszy z nich
        int mu = pula_rodzicielska.GetLength(0);
        oceny = new double[mu];

        for (int j = 0; j < mu; j++)
        {
            oceny[j] = Helper.FunctionF(pula_rodzicielska[j, 0], pula_rodzicielska[j, 1]);

            if (oceny[j] > oceny[najlepszy_osobnik])
            {
                najlepszy_osobnik = j;
            }
        }
    }
}
