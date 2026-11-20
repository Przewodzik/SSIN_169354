using System;
using System.Linq;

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

    public static void PSO
    (
        int N,
        double r_inercji,
        double r_glob,
        double r_lok,
        double[] x_min,
        double[] x_max,
        int iteracje_liczba,
        Random random
    )
    {

        // Liczba cech osobników
        var n = x_min.Length;

        // Populacja
        var X = new double[N, n];

        // Optima lokalne
        var X_lok = new double[N, n];

        // Kopia najlepszego osobnika
        var x_glob = new double[n];
      
        // 2. Stworzenie populacji oraz skopiowanie tych wartości do Optim lokalnych
        for (int j = 0; j < N; j++)
        {
            for (int i = 0; i < n; i++)
            {
                //Tworzenie populacji
                X[j,i] = x_min[i] + random.NextDouble() * (x_max[i] - x_min[i]);

                //Skopiowanie wartości
                X_lok[j,i] = X[j,i];
            }
        }

        // 3. Stworzenie tablicy dwuwymiarowej określającej prędkość o rozmiarze N x n 
        var V = new double[N,n];
       

        // 4. Wykonaj algorytm w pętli przez iteracje_liczba razy
        for (int iter = 0; iter < iteracje_liczba; iter++)
        {
            //Oceny populacji
            var oceny = new double[N];

            // 4.1 Ocena wszystkich osobników za pomocą funkcji F() F(x1,x2)=sin(x1*0.05)+sin(x2*0.05)+0.4*sin(x1*0.15)*sin(x2*0.15)
            for (int j = 0; j < N; j++)
            {
               oceny[j] = Helper.FunctionF(X[j,0], X[j,1]);
            }

            // 4.2 Jeśli to pierwsza iteracja to x_glob = najlepszy osobnik
            if (iter == 0)
            {
                var maxWartosc = oceny.Max();
                var najlpszy_j = Array.IndexOf(oceny, maxWartosc);

                for (int i = 0; i < n; i++)
                {
                    x_glob[i] = X[najlpszy_j,i]; 
                }

            }

            // 4.3 Jeśli to nie jest pierwsza iteracja i najlepszy osobnik wśród obecnej populacji jest lepszy niż xglob
            else
            {
                // Poszukiwanie najlepszego osobnika
                var maxWartosc = oceny.Max();
                var ocena_x_glob = Helper.FunctionF(x_glob[0], x_glob[1]);

                if (maxWartosc > ocena_x_glob)
                {
                    var najlpszy_j = Array.IndexOf(oceny, maxWartosc);

                    for (int i = 0; i < n; i++)
                    {
                        x_glob[i] = X[najlpszy_j,i]; 
                    }

                }
            }

            // 4.4 Wykonanie pętli po wszystkich osobnikach
            for (int j = 0; j < N; j++)
            {
                var ocena_x = Helper.FunctionF(X[j,0], X[j,1]);
                var ocena_x_lok = Helper.FunctionF(X_lok[j,0], X_lok[j,1]);

                // 4.4.1 Jeśli ocena x(lok)j jest gorsza niż ocena xj wtedy x(lok)j  := xj
                if (ocena_x > ocena_x_lok)
                {
                    for (int i = 0; i < n; i++)
                    {
                        X_lok[j,i] = X[j,i];
                    }
                }
            }

            //  4.5 Wykonanie pętli po wszystkich osobnikach
            for (int j = 0; j < N; j++)
            {
                // 4.5.1. Wylosuj wartości rndglob, rndlok z przedziału (0;1)
                var rnd_glob = random.NextDouble();
                var rnd_lok = random.NextDouble();

                // 4.5.2 Pętla po wszystkich atrybutach
                for (int i = 0; i < n; i++)
                {
                    // 4.5.2.1 Wyliczenie nowej prędkości wzorem Vj,i := Vj,i *rinercji + (xglob,i – xj,i)*rglob*rndglob + (x(lok)j,i – xj,i)*rlok*rndlok 
                    V[j,i] = Helper.CalculateV(r_inercji, r_glob, r_lok, rnd_glob, rnd_lok, x_glob[i], X[j,i], V[j,i], X_lok[j,i]);

                    // 4.5.2.2 Zastosowanie wyznaczonej prędkości
                    X[j,i] = X[j,i] + V[j,i];
                    
                }
            }

        }

    }
}
