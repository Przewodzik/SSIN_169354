namespace lab_03.Utils;
public static class Distance
{
    public static double Euclidean(int pay, int pax, int pby, int pbx)
    {
        return Math.Sqrt(Math.Pow(pay - pby, 2) + Math.Pow(pax - pbx, 2));
    }

    public static double Manhattan(int pay, int pax, int pby, int pbx)
    {
        return Math.Abs(pay - pby) + Math.Abs(pax - pbx);
    }

    public static double Chebyshev(int pay, int pax, int pby, int pbx)
    {
        return Math.Max(Math.Abs(pay - pby), Math.Abs(pax - pbx));
    }
}
