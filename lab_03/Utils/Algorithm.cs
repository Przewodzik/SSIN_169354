using System;
using lab_03.Classes;

namespace lab_03.Utils;

public class Algorithm
{
    public static double miara_niepodobienstwa
    (
        int[,] BA, 
        int[,] BB,
        Func<int, int, int, int, double> distance,
        List<MatchStep>? historia = null
    )
    {
        // 1.  miara := 0
        double miara = 0;

        // 2. Wykonaj pętlę dla każdego czarnego punktu o pozycji (pay, pax) w BA
        for (int pay = 0 ; pay < BA.GetLength(0) ; pay++)
        {
            for (int pax = 0; pax < BA.GetLength(1); pax ++)
            {
                if (BA[pay, pax] == 1)
                {
                    // 2.1 odl_min = + nieskończoność
                    var odl_min = Double.PositiveInfinity;

                    // 2.2 Wykonaj pętlę dla każdego czarnego punktu o pozycji (pby, pbx) w BB
                    for (int pby = 0; pby < BB.GetLength(0); pby++)
                    {
                        for (int pbx = 0; pbx < BB.GetLength(1); pbx++)
                        {
                            if (BB[pby, pbx] == 1)
                            {
                                // 2.2.1  odl_akt := odległość między punktami (pay, pax) a (pby, pbx)
                                var odl_akt = distance(pay, pax, pby, pbx);

                                // 2.2.2 odl_min := min{odl_min, odl_akt}
                                odl_min = Math.Min(odl_min, odl_akt);
                            }
                        }
                    }

                    // 2.3 miara := miara +  odl_min
                    miara += odl_min;

                    //Zapis kroku
                    historia?.Add(new MatchStep(pay, pax, odl_min, miara));
                }  
            }
        }

        return miara;
    }

    public static double miara_podobienstwa_obustronnego
    (
        int[,] BA, 
        int[,] BB,
        Func<int, int, int, int, double> distance
    )
    {
        return -(miara_niepodobienstwa(BA,BB, distance) + miara_niepodobienstwa(BB,BA, distance));
    }
}
