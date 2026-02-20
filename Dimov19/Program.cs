using System;

internal class Program
{
    private static void Main()
    {
        double radius = double.Parse(Console.ReadLine());

        double circumference = 2 * Math.PI * radius;

        Console.WriteLine(circumference.ToString("F2"));
    }
}