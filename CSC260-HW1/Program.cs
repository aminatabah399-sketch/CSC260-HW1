
using System;

namespace CSC260_HW1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create 2 Squares
            Square square1 = new Square();        // default constructor
            Square square2 = new Square(4.0);     // parameterized constructor

            // Create 2 Triangles
            Triangle triangle1 = new Triangle();                    // default constructor
            Triangle triangle2 = new Triangle(6.0, 4.0, 6.0, 5.0, 5.0); // parameterized constructor

            // Print results
            Console.WriteLine("=== Squares ===");
            Console.WriteLine($"Square1 - Area: {square1.CalculateArea()}, Perimeter: {square1.CalculatePerimeter()}");
            Console.WriteLine($"Square2 - Area: {square2.CalculateArea()}, Perimeter: {square2.CalculatePerimeter()}");

            Console.WriteLine("\n=== Triangles ===");
            Console.WriteLine($"Triangle1 - Area: {triangle1.CalculateArea()}, Perimeter: {triangle1.CalculatePerimeter()}");
            Console.WriteLine($"Triangle2 - Area: {triangle2.CalculateArea()}, Perimeter: {triangle2.CalculatePerimeter()}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
