using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSC260_HW1
{
    public class Triangle
    {
        // Attributes
        public double Base { get; set; }
        public double Height { get; set; }
        public double SideLength1 { get; set; }
        public double SideLength2 { get; set; }
        public double SideLength3 { get; set; }

        // 1) Default constructor
        public Triangle()
        {
            Base = 1.0;
            Height = 1.0;
            SideLength1 = 1.0;
            SideLength2 = 1.0;
            SideLength3 = 1.0;
        }

        // 2) Parameterized constructor (base + height + 3 sides)
        public Triangle(double b, double h, double s1, double s2, double s3)
        {
            Base = b;
            Height = h;
            SideLength1 = s1;
            SideLength2 = s2;
            SideLength3 = s3;
        }

        // 3) Another constructor (base + height only, assume it's a right triangle)
        public Triangle(double b, double h)
        {
            Base = b;
            Height = h;
            SideLength1 = b;
            SideLength2 = h;
            SideLength3 = System.Math.Sqrt(b * b + h * h); // hypotenuse
        }

        public double CalculateArea()
        {
            return 0.5 * Base * Height;
        }

        public double CalculatePerimeter()
        {
            return SideLength1 + SideLength2 + SideLength3;
        }
    }
}
