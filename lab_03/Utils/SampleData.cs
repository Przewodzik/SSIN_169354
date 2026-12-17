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
}
