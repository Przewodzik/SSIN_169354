using lab_02.Utils;

namespace lab_02.Classes;

public class PsoState
{
    public int iteration;
    public double[,] X;
    public double[] x_glob;
    public double[] oceny;
    public double ocena_x_glob;

    public PsoState(int iteration, double[,] X, double[] x_glob)
    {
        this.iteration = iteration;

        //Kopie, bo algorytm dalej zmienia tablice
        this.X = (double[,])X.Clone();
        this.x_glob = (double[])x_glob.Clone();

        //Oceny osobników
        int N = X.GetLength(0);
        oceny = new double[N];

        for (int j = 0; j < N; j++)
        {
            oceny[j] = Helper.FunctionF(X[j, 0], X[j, 1]);
        }

        ocena_x_glob = Helper.FunctionF(x_glob[0], x_glob[1]);
    }
}
