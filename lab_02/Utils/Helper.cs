using System;

namespace lab_02.Utils;

public class Helper
{
    public static double FunctionF(double x1, double x2)
    {
        return Math.Sin(x1 * 0.05) + Math.Sin(x2 * 0.05) + 0.4 * Math.Sin(x1 * 0.15) * Math.Sin(x2 * 0.15);
    }

    public static double CalculateV
    (
        double r_inercji,
        double r_glob,
        double r_lok,
        double rnd_glob,
        double rnd_lok,
        double x_glob,
        double x,
        double V,
        double x_lok
    )
    {
        return V * r_inercji + (x_glob - x) * r_glob * rnd_glob + (x_lok - x) * r_lok * rnd_lok; 
    }
}
