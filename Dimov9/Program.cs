//9.Calculate
using System;

internal class Program
{
    private static void Main()
    {
        int numOne = int.Parse(Console.ReadLine());
        int numTwo = int.Parse(Console.ReadLine());

        Console.WriteLine("The sum is: " + (numOne + numTwo));
        Console.WriteLine("The difference is: " + (numOne - numTwo));
        Console.WriteLine("The product is: " + (numOne * numTwo));
        Console.WriteLine("The average is: " + ((numOne + numTwo) / 2.0).ToString("F6"));
    }
}