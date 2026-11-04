namespace lab_01.Utils
{
    public static class Distance
    {

        public static double DistanceX1(double[] pointA, double[] pointB)
        {
            return Math.Abs(pointA[0] - pointB[0]);
        }
       
       public static double Euclidean(double[] pointA, double[] pointB)
        {
            double sum = 0;

            for (int i = 0; i < pointA.Length; i++)
            {
                sum += Math.Pow(pointA[i] - pointB[i], 2);
            }

            return Math.Sqrt(sum);
        }

        public static double Manhattan(double[] pointA, double[] pointB)
        {
            double sum = 0;

            for (int i = 0; i < pointA.Length; i++)
            {
                sum += Math.Abs(pointA[i] - pointB[i]);
            }

            return sum;
        }

        public static double Chebyshev(double[] pointA, double[] pointB)
        {
            double max = 0;

            for (int i = 0; i < pointA.Length; i++)
            {
                var value = Math.Abs(pointA[i] - pointB[i]);

                if ( value > max )
                {
                    max = value;
                }
            }

            return max;
        }

        public static double Minkowski(double[] pointA, double[] pointB, double minK)
        {
            if (minK <= 0)
            {
                throw new ArgumentOutOfRangeException("MinK","nie może być równe albo mniejsze od 0");
            }
            double sum = 0;

            for (int i = 0; i < pointA.Length; i++)
            {
                sum += Math.Pow(Math.Abs(pointA[i] - pointB[i]), minK);
            }

            return Math.Pow(sum, 1 / minK);
        }
    }
}