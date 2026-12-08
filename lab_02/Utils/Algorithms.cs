using System;
using System.Linq;
using lab_02.Classes;

namespace lab_02.Utils;

public class Algorithms
{
    public static List<OnePlusOneState> OnePlusOne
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

        //Historia iteracji do wyświetlenia
        var historia = new List<OnePlusOneState> { new OnePlusOneState(0, x, y, rozrzut) };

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

            //Zapis stanu po iteracji
            historia.Add(new OnePlusOneState(i + 1, x, y, rozrzut));
        }

        return historia;
    }

    public static List<PsoState> PSO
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
       

        //Historia iteracji do wyświetlenia
        var historia = new List<PsoState>();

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

            //Zapis stanu: położenia po iter ruchach i aktualny x_glob
            historia.Add(new PsoState(iter, X, x_glob));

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

        //Stan po ostatnim ruchu
        historia.Add(new PsoState(iteracje_liczba, X, x_glob));

        return historia;
    }

    public static List<MuPlusLambdaState> MuPlusLambda
    (
        int mu,
        int lambda,
        int iteracje_liczba,
        int turniej_rozmiar,
        double mutacja_poziom,
        Random random
    )
    {
        var pula_rodzicielska = new double[mu, 2];
        var oceny_puli_rodzicielskiej = new double[mu];

        // 1. Stworzenie w losowy sposób puli rodzicielskiej 
        for (int i = 0; i < mu; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                pula_rodzicielska[i,j] = random.NextDouble() * 100;
            }
        }

        //Historia iteracji do wyświetlenia
        var historia = new List<MuPlusLambdaState> { new MuPlusLambdaState(0, pula_rodzicielska) };

        // 2 Wykonanie pętli iteracje_liczba razy
        for (int i = 0; i < iteracje_liczba; i++)
        {
            // 2.1 Ocena każdego osobnika przy pomocy funkcji przystosowania
            for (int j = 0; j < mu; j++)
            {
                oceny_puli_rodzicielskiej[j] = Helper.FunctionF(pula_rodzicielska[j,0], pula_rodzicielska[j,1]);
            }

            // 2.2 Stworzenie pustej puli potomnej nowych osobników
            var pula_potomna = new double[lambda, 2];

            for (int j = 0; j < lambda; j++)
            {
                // Lista przechowująca indeksy osobników do turnieju
                var oss_turniej = new List<int>();

                while(oss_turniej.Count != turniej_rozmiar)
                {
                    var indeks_losowego_osobnika = random.Next(mu);

                    if (!oss_turniej.Contains(indeks_losowego_osobnika))
                    {
                     oss_turniej.Add(indeks_losowego_osobnika);   
                    }
                }

                // Najlepszy osobnik ze zbioru oss_turniej (indeks osobnika w )
                int os_n = 0;
                double najlepszy_wynik = Double.NegativeInfinity;

                // 2.3.1.2 Niech os_n będzie najlepszym osobnikiem ze zbioru oss_turniej biorąc pod uwagę unkcję przystosowania F()
                for (int k = 0; k < turniej_rozmiar; k++)
                {
                    var indeks_osobnika = oss_turniej[k];
                    double wynik = Helper.FunctionF(pula_rodzicielska[indeks_osobnika, 0], pula_rodzicielska[indeks_osobnika, 1]);

                    if (wynik > najlepszy_wynik)
                    {
                        najlepszy_wynik = wynik;
                        os_n = oss_turniej[k];
                    }

                }

                // 2.3.2 Dokonanie mutacji na os_n poprzez dodanie do  x1,x2 tego osobnika drobnej wartości z przedziału [-mutacja_poziom; +mutacja_poziom]
                for (int k = 0; k < 2; k++)
                {
                    pula_potomna[j,k] = pula_rodzicielska[os_n,k] + (-mutacja_poziom + random.NextDouble() * (2 * mutacja_poziom)); 
                }

            }

            // 2.4 Oceny puli potomne
            var oceny_puli_potomnej = new double[lambda];

            for (int j = 0; j < lambda; j++)
            {
                oceny_puli_potomnej[j] = Helper.FunctionF(pula_potomna[j,0],pula_potomna[j,1]);
            }

            // 2.5 Nowa pula rodzicielska z µ najlepszych z puli rodzicielskiej i potomnej

            // Połączenie puli rodzicielskiej i potomnej
            var pula_polaczona = new double[mu + lambda, 2];
            var oceny_puli_polaczonej = new double[mu + lambda];

            for (int j = 0; j < mu; j++)
            {
                pula_polaczona[j,0] = pula_rodzicielska[j,0];
                pula_polaczona[j,1] = pula_rodzicielska[j,1];
                oceny_puli_polaczonej[j] = oceny_puli_rodzicielskiej[j];
            }

            for (int j = 0; j < lambda; j++)
            {
                pula_polaczona[mu + j,0] = pula_potomna[j,0];
                pula_polaczona[mu + j,1] = pula_potomna[j,1];
                oceny_puli_polaczonej[mu + j] = oceny_puli_potomnej[j];
            }

            // Wybór µ najlepszych
            var wybrane = new List<int>();

            for (int m = 0; m < mu; m++)
            {
                int indeks_max = -1;
                double max = double.NegativeInfinity;

                for (int j = 0; j < mu + lambda; j++)
                {
                    if (!wybrane.Contains(j) && oceny_puli_polaczonej[j] > max)
                    {
                        max = oceny_puli_polaczonej[j];
                        indeks_max = j;
                    }
                }

                wybrane.Add(indeks_max);

                // Przepisanie do nowej puli rodzicielskiej
                pula_rodzicielska[m,0] = pula_polaczona[indeks_max,0];
                pula_rodzicielska[m,1] = pula_polaczona[indeks_max,1];
            }

            //Zapis stanu po iteracji
            historia.Add(new MuPlusLambdaState(i + 1, pula_rodzicielska));
        }

        //Indeks najlepszego osobnika
        int najlepszy_osobnik = 0;
        
        // 3. Wybranie najlepszego osobnika
        for (int i = 0; i < mu ; i ++)
        {
            oceny_puli_rodzicielskiej[i] = Helper.FunctionF(pula_rodzicielska[i,0], pula_rodzicielska[i,1]);
        }

        var maks_wartosc = oceny_puli_rodzicielskiej.Max();
        najlepszy_osobnik = Array.IndexOf(oceny_puli_rodzicielskiej, maks_wartosc);

        return historia;
    }
}
