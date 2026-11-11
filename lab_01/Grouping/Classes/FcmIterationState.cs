namespace Grouping.Classes;


public class FcmIterationState
{
    public int iteration;
    public double[,] U;
    public double[,] V;

    //Grupa próbki (przynależność powyżej progu) albo -1
    public int[] u = [];

    public List<GroupState> groupStates = [];

    //Próbki bez grupy
    public GroupState unassignedState;

    public FcmIterationState
    (
        int iteration,
        double[,] U,
        double[,] V,
        List<double[]> samples,
        double threshold
    )
    {
        this.iteration = iteration;
        this.U = U;
        this.V = V;

        int m = U.GetLength(0);
        int M = U.GetLength(1);

        //Przypisanie próbek do grup
        this.u = new int[M];

        for (int s = 0; s < M; s++)
        {
            this.u[s] = -1;

            for (int j = 0; j < m; j++)
            {
                if (U[j, s] > threshold)
                {
                    this.u[s] = j;
                }
            }
        }

        //Statystyki grup
        for (int j = 0; j < m; j++)
        {
            this.groupStates.Add(CalculateGroupState(j, samples));
        }

        //Statystyki próbek bez grupy
        this.unassignedState = CalculateGroupState(-1, samples);
    }

    private GroupState CalculateGroupState(int group, List<double[]> samples)
    {
        int count = 0;
        double minX1 = double.PositiveInfinity, maxX1 = double.NegativeInfinity;
        double minX2 = double.PositiveInfinity, maxX2 = double.NegativeInfinity;

        for (int s = 0; s < samples.Count; s++)
        {
            if (u[s] == group)
            {
                count++;
                minX1 = Math.Min(minX1, samples[s][0]);
                maxX1 = Math.Max(maxX1, samples[s][0]);
                minX2 = Math.Min(minX2, samples[s][1]);
                maxX2 = Math.Max(maxX2, samples[s][1]);
            }
        }

        return new GroupState
        {
            group = group,
            minX1 = minX1,
            maxX1 = maxX1,
            minX2 = minX2,
            maxX2 = maxX2,
            samplesCount = count
        };
    }
}
