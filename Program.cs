﻿// See https://aka.ms/new-console-template for more information
using BubbleSort;


Console.WriteLine("\nOrdenação com BubbleSort\n");

int[] arrNumbers =
    new int[] { 50, -77, 16, -35, -67, 92, 7};

foreach (var number in arrNumbers)
    Console.Write($" [{number}] ");

var arrOrdered = BubbleSortOrder.Sort<int>(arrNumbers);

Console.WriteLine("\n\n Ordenado : \n");
foreach (var number in arrOrdered)
    Console.Write($" [{number}] ");