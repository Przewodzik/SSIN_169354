using System;

namespace lab_02.Utils;

public class Algorithms
{
    public static void OnePlusOne
    (
        double rozrzut,
        double wsp_przyrostu,
        int l_iteracji,
        double zakres_zmiennosci_od,
        double zakres_zmiennosci_do,
        Random random
    )
    {
        // 1. Wylosowanie wartości x zakresu zmiennosci
        var x = zakres_zmiennosci_od + random.NextDouble() * (zakres_zmiennosci_do - zakres_zmiennosci_od);

        // 2. Wartość funkcji przystosowania
        var y = Math.Sin(x / 10) * Math.Sin(x / 200);

        // 3. Pęta l_iteracji razy
        for (int i = 0; i < l_iteracji; i++)
        {
            // 3.1 x + zmienna losowa z przedziału [-rozrzut; +rozrzut]
            var random_rozrzut = -rozrzut + random.NextDouble() * (2 * rozrzut);
            var x_pot = x + random_rozrzut;

            // 3.2 jeśli wartość parametru xpot przekroczyła dozwolony przedział (zakres_zmienności ) to go przyciąć 
            x_pot = Math.Clamp(x_pot, zakres_zmiennosci_od, zakres_zmiennosci_do);

            // 3.3 wartość funkcji przystosowania dla x_pot
            var y_pot = Math.Sin(x_pot / 10) * Math.Sin(x_pot / 200);

            // 3.4 jeśli uzyskano nie gorszy wynik (ypot >= y)
            if (y_pot >= y)
            {
                x = x_pot;
                y = y_pot;
                rozrzut *= wsp_przyrostu;
            }
            // 3.5 jeśli uzyskano gorszy wynik (ypot < y)
            else
            {
                rozrzut /= wsp_przyrostu;
            }
            
        } 

    }
}
