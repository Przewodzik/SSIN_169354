namespace Grouping.Classes;


public class IterationState
{
    public int iteration;
    public int[] u = [];
    public List<double[]> V = [];
    public List<GroupState> groupStates = [];

    public IterationState
    (
        int iteration, 
        int[] u, 
        List<double[]> V, 
        List<double[]> samples
    )
    {
        this.iteration = iteration;
        this.u = u;
        this.V = V;

        for (int j = 0; j < V.Count; j++)
        {
            int count = 0;
            double minX1 = double.PositiveInfinity, maxX1 = double.NegativeInfinity;
            double minX2 = double.PositiveInfinity, maxX2 = double.NegativeInfinity;

            for (int s = 0; s < samples.Count; s++)
            {
                if (u[s] == j)
                {
                    count++;
                    minX1 = Math.Min(minX1, samples[s][0]);
                    maxX1 = Math.Max(maxX1, samples[s][0]);
                    minX2 = Math.Min(minX2, samples[s][1]);
                    maxX2 = Math.Max(maxX2, samples[s][1]);
                }
            }

            this.groupStates.Add(new GroupState
            {
                group = j,
                minX1 = minX1,
                maxX1 = maxX1,
                minX2 = minX2,
                maxX2 = maxX2,
                samplesCount = count
            });
        }

        
    }
}

public class GroupState
{
    public int group;
    public double minX1;
    public double maxX1;
    public double minX2;
    public double maxX2;
    public int samplesCount;
}