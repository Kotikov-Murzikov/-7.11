
using System;
class Program
{
    static void Main()
    {
        //Console.Write("Введите n: ");
        //int n = int.Parse(Console.ReadLine());

        double h = 1;

        for (int i = 1; i <= 8; i++)
        {
            Console.Write($"Введите a{i}");
            h *= double.Parse(Console.ReadLine());

        }
        

        Console.WriteLine($"{h}");
    }
}