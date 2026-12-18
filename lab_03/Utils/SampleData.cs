using System;

namespace lab_03.Utils;

public static class SampleData
{
    //Bitmapy wzorcowe
    public static readonly int[][,] znaki_wz =
    [
        new int[,]
        {
            { 0, 0, 0, 1 },
            { 0, 0, 1, 1 },
            { 0, 1, 0, 1 },
            { 0, 0, 0, 1 },
            { 0, 0, 0, 1 }
        },
        new int[,]
        {
            { 0, 1, 1, 1 },
            { 1, 0, 0, 1 },
            { 0, 0, 1, 0 },
            { 0, 1, 0, 0 },
            { 1, 1, 1, 1 }
        },
        new int[,]
        {
            { 1, 1, 1, 0 },
            { 0, 0, 0, 1 },
            { 1, 1, 1, 1 },
            { 0, 0, 0, 1 },
            { 1, 1, 1, 0 }
        }
    ];

    //Bitmapy testowe
    public static readonly int[][,] znaki_tst =
    [
        new int[,]
        {
            { 0, 0, 0, 0 },
            { 0, 0, 1, 1 },
            { 0, 1, 1, 1 },
            { 0, 0, 0, 1 },
            { 0, 0, 0, 1 }
        },
        new int[,]
        {
            { 1, 1, 1, 1 },
            { 0, 0, 0, 1 },
            { 1, 1, 1, 1 },
            { 0, 0, 1, 1 },
            { 1, 1, 1, 1 }
        },
        new int[,]
        {
            { 1, 1, 1, 1 },
            { 0, 0, 0, 1 },
            { 0, 0, 1, 0 },
            { 1, 1, 0, 0 },
            { 1, 1, 1, 1 }
        }
    ];

    //Przesunięcie bitmapy w lewo o 1
    public static int[,] ShiftLeft(int[,] bitmapa)
    {
        int rows = bitmapa.GetLength(0);
        int cols = bitmapa.GetLength(1);
        var wynik = new int[rows, cols];

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols - 1; x++)
            {
                wynik[y, x] = bitmapa[y, x + 1];
            }
        }

        return wynik;
    }
}
