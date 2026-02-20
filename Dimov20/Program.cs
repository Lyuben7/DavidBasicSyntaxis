using System;

internal class Program
{
    private static void Main()
    {
        double distance = double.Parse(Console.ReadLine());
        double fuel = double.Parse(Console.ReadLine());

        double efficiency = distance / fuel;

        Console.WriteLine(efficiency);
    }
}