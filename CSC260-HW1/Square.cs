using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSC260_HW1
{
    public class Square
    {
        public double SideLength { get; set; }

        // 1) Default constructor
        public Square()
        {
            SideLength = 1.0;
        }

        // 2) Parameterized constructor
        public Square(double sideLength)
        {
            SideLength = sideLength;
        }

        // 3) Another constructor (just to satisfy 3 constructors)
        // Example: takes an int and converts to double
        public Square(int sideLength)
        {
            SideLength = (double)sideLength;
        }

        public double CalculateArea()
        {
            return SideLength * SideLength;
        }

        public double CalculatePerimeter()
        {
            return 4 * SideLength;
        }
    }
}
