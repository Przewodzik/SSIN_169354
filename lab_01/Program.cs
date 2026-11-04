using lab_01.Utils;

var random = new Random(123);

// Wczytanie danych z pliku
string[] lines = File.ReadAllLines("spiralka.csv");
var samples = new List<double[]>();

foreach(string line in lines)
{
    if (!string.IsNullOrWhiteSpace(line))
    {
        var values = line.Split(',').Select(double.Parse).ToArray();
        samples.Add(values);
    }
}

// Liczba grup
int m = 4;

// Liczba iteracji 
int iters = 10;

// Liczba próbek
int M = samples.Count();

//Przypisanie do grup
var u = new int[samples.Count];

// Wylosowanie środków V
var V = Helper.InitializeCenters(samples, m, random);


for (var i = 0; i < iters; i++)
{
    //Przypisanie próbek do odpowiednich grup
    u = Helper.AssignToGroups(samples, V, Distance.DistanceX1);

    //Aktualizacja środków
    Helper.UpdateCenters(samples, u, V);

    // Raport: stan po każdej iteracji
    Console.WriteLine($"=== Iteracja {i + 1} ===");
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

        Console.WriteLine($"Grupa {j}: środek [{V[j][0]:F4}, {V[j][1]:F4}], próbek: {count}");
        Console.WriteLine($"   x1: min {minX1:F4}, max {maxX1:F4}");
        Console.WriteLine($"   x2: min {minX2:F4}, max {maxX2:F4}");
    }

    // Wykres stanu po tej iteracji
    Directory.CreateDirectory("wykresy");
    Plotter.SaveGroups(samples, u, V, $"k-średnie, m = {m}, po {i + 1} iteracjach", $"wykresy/iteracja_{i + 1:D2}.png");
}




