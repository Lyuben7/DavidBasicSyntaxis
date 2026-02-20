using System;

namespace DavidBasicSyntaxis
{
    internal class Program
    {
        private static void Main()
        {
            // Тук извикваш упражненията, които искаш да тестваш
            // Например:
            //Exercise1();
            //Exercise2();
            //Exercise3();
            //Exercise4();
            //Exercise5();
            //Exercise6();
            //Exercise7();
            //Exercise8();
            //Exercise9();
            //Exercise10();
            //Exercise11();
            //Exercise12();
            //Exercise13();
            //Exercise14();
            //Exercise15();
            //Exercise16();
            //Exercise17();
            //Exercise18();
            //Exercise19();
            Exercise20();
        }

        // 1. Create new project
        private static void Exercise1()
        {
            Console.WriteLine("New project created!");
        }

        // 2. First Program
        private static void Exercise2()
        {
            Console.WriteLine("Hello, world!");
        }

        // 3. Different data types
        private static void Exercise3()
        {
            int intValue = 100;
            double doubleValue = 3.15;
            Console.WriteLine(intValue);
            Console.WriteLine(doubleValue);
        }

        // 4. Read User Input - Name
        private static void Exercise4()
        {
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();
            Console.WriteLine($"Hello, {name}!");
        }

        // 5. Read different data
        private static void Exercise5()
        {
            Console.Write("Enter text: ");
            string text = Console.ReadLine();

            Console.Write("Enter symbol: ");
            char symbol = Console.ReadLine()[0];

            Console.Write("Enter integer: ");
            int integer = int.Parse(Console.ReadLine());

            Console.Write("Enter real number: ");
            double real = double.Parse(Console.ReadLine());

            Console.WriteLine("\nEach variable on a new line:");
            Console.WriteLine(text);
            Console.WriteLine(symbol);
            Console.WriteLine(integer);
            Console.WriteLine(real);

            Console.WriteLine("\nAll variables on one line:");
            Console.WriteLine(text);
            Console.WriteLine(symbol);
            Console.WriteLine(integer);
            Console.WriteLine(real);
        }

        // 6. Printing (вече включено в Exercise5)
        private static void Exercise6() => Exercise5();

        // 7. Weather Forecast
        private static void Exercise7()
        {
            Console.Write("Enter city: ");
            string city = Console.ReadLine();
            Console.Write("Enter degrees: ");
            int degrees = int.Parse(Console.ReadLine());
            Console.WriteLine($"Today in {city} it is {degrees} degrees.");
        }

        // 8. Kilometers to Miles
        private static void Exercise8()
        {
            Console.Write("Enter kilometers: ");
            double km = double.Parse(Console.ReadLine());
            double miles = km * 0.621371192;
            Console.WriteLine($"Miles: {miles}");
        }

        // 9. Calculate
        private static void Exercise9()
        {
            Console.Write("Enter first integer: ");
            int numOne = int.Parse(Console.ReadLine());
            Console.Write("Enter second integer: ");
            int numTwo = int.Parse(Console.ReadLine());

            Console.WriteLine($"The sum is: {numOne + numTwo}");
            Console.WriteLine($"The difference is: {numOne - numTwo}");
            Console.WriteLine($"The product is: {numOne * numTwo}");
            Console.WriteLine($"The average is: {(numOne + numTwo) / 2.0}");
        }

        // 10. Time
        private static void Exercise10()
        {
            Console.Write("Enter minutes: ");
            int totalMinutes = int.Parse(Console.ReadLine());
            int hours = totalMinutes / 60;
            int minutes = totalMinutes % 60;
            Console.WriteLine($"{hours:D2}:{minutes:D2}");
        }

        // 11. Speed
        private static void Exercise11()
        {
            Console.Write("Distance (meters): ");
            double distance = double.Parse(Console.ReadLine());
            Console.Write("Hours: ");
            double hours = double.Parse(Console.ReadLine());
            Console.Write("Minutes: ");
            double minutes = double.Parse(Console.ReadLine());
            Console.Write("Seconds: ");
            double seconds = double.Parse(Console.ReadLine());

            double totalSeconds = hours * 3600 + minutes * 60 + seconds;
            double speed = distance / totalSeconds;
            Console.WriteLine(speed);
        }

        // 12. Painting
        private static void Exercise12()
        {
            Console.Write("Total paint (kg): ");
            double n = double.Parse(Console.ReadLine());
            double paintPerRoom = n / 3;
            double red = paintPerRoom / 8.0;
            double yellow = 4 * red;
            double white = 2 * yellow;
            Console.WriteLine($"Red: {red:F4}");
            Console.WriteLine($"Yellow: {yellow:F4}");
            Console.WriteLine($"White: {white:F4}");
        }

        // 13. Office
        private static void Exercise13()
        {
            Console.Write("Cost of first cabinet: ");
            double n = double.Parse(Console.ReadLine());
            double second = n * 0.8;
            double third = 1.15 * (n + second);
            double total = n + second + third;
            Console.WriteLine($"{total:F3}");
        }

        // 14. Journey
        private static void Exercise14()
        {
            Console.Write("Speed of first car: ");
            double x = double.Parse(Console.ReadLine());
            Console.Write("Speed of second car: ");
            double y = double.Parse(Console.ReadLine());

            double firstDistance = x * 5; // 2 hours + 3 hours
            double secondDistance = y * 3; // 3 hours after second car leaves
            double distanceBetween = Math.Abs(firstDistance - secondDistance);
            Console.WriteLine(distanceBetween);
        }

        // 15. Body Mass Index (BMI)
        private static void Exercise15()
        {
            Console.Write("Weight (kg): ");
            double weight = double.Parse(Console.ReadLine());
            Console.Write("Height (m): ");
            double height = double.Parse(Console.ReadLine());
            double bmi = weight / (height * height);
            Console.WriteLine($"{bmi:F2}");
        }

        // 16. Water Consumption
        private static void Exercise16()
        {
            Console.Write("Total weekly consumption (liters): ");
            double total = double.Parse(Console.ReadLine());
            Console.Write("Number of people: ");
            double people = double.Parse(Console.ReadLine());
            double dailyPerPerson = total / 7 / people;
            Console.WriteLine($"{dailyPerPerson:F2}");
        }

        // 17. Electricity Bill
        private static void Exercise17()
        {
            Console.Write("Units consumed: ");
            double units = double.Parse(Console.ReadLine());
            Console.Write("Rate per unit: ");
            double rate = double.Parse(Console.ReadLine());
            double totalBill = units * rate + 10;
            Console.WriteLine($"{totalBill:F2}");
        }

        // 18. Average Speed
        private static void Exercise18()
        {
            Console.Write("Distance (km): ");
            double D = double.Parse(Console.ReadLine());
            Console.Write("Time (h): ");
            double T = double.Parse(Console.ReadLine());
            double speed = D / T;
            Console.WriteLine($"{speed:F2}");
        }

        // 19. Fuel Efficiency
        private static void Exercise19()
        {
            Console.Write("Distance (km): ");
            double D = double.Parse(Console.ReadLine());
            Console.Write("Fuel (L): ");
            double F = double.Parse(Console.ReadLine());
            double efficiency = D / F;
            Console.WriteLine($"{efficiency:F2}");
        }

        // 20. Circle Circumference
        private static void Exercise20()
        {
            Console.Write("Radius: ");
            double R = double.Parse(Console.ReadLine());
            double circumference = 2 * Math.PI * R;
            Console.WriteLine($"{circumference:F2}");
        }
    }
}