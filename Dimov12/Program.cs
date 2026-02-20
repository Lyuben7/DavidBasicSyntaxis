using System;

internal class Program
{
    private static void Main()
    {
        double n = double.Parse(Console.ReadLine());
        double paintPerRoom = n / 3;

        double red = paintPerRoom / 13;
        double yellow = 4 * red;
        double white = 8 * red;

        Console.WriteLine("Red: " + red.ToString("F4"));
        Console.WriteLine("Yellow: " + yellow.ToString("F4"));
        Console.WriteLine("White: " + white.ToString("F4"));
    }
}