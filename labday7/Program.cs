using System;
using System.Collections.Generic;
using System.Text;

namespace labday7
{

    class program
    {

        static void Main(string[] args)
        {
            Square square = new Square(2);
            Reqtangel reqtangel = new Reqtangel(3,4);
            Circle circle = new Circle(4);
            Shape[] shapes = new Shape[3];
            shapes[0] = square;
            shapes[1] = reqtangel;
            shapes[2] = circle;
            Console.WriteLine(shapes[0].CalcArea());
            Console.WriteLine(shapes[1].CalcArea());
            Console.WriteLine(shapes[2].CalcArea());
            Console.WriteLine();
            Picture picture = new Picture();
            double res = picture.calctotalAreas(shapes);
            Console.WriteLine(res);

            Square[] squares = new Square[3];
            picture.calctotalAreas(squares);
        }
    }
}