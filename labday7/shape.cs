using System;
using System.Collections.Generic;
using System.Text;

namespace labday7
{
   abstract class Shape
   {
        int Y;
        int X;
        double R;
        public int y
        {
            set { Y = value; }
            get { return Y; }
        }
        public int x
        {
            set { X = value; }
            get { return X; }
        }
        public double r
        {
            set { R = value; }
            get { return R; }
        }
        public abstract double CalcArea();
        
    }
    class Square : Shape
    {
        public Square(int _x)
        {
            x = _x;
        }
        public override double CalcArea() // هي تعني أن الميثود الموجودة في الـ Child Class تخفي ميثود بنفس الاسم موجودة في الـ Parent Class.
        {
            return x * x;
        }
    }
    class Reqtangel : Shape
    {
        public Reqtangel(int _x, int _y)
        {
            y = _y;
            x = _x;
        }
        public override double CalcArea()
        {
            return x * y;
        }

    }
    class Circle : Shape
    {
        const double pi = Math.PI;
        public Circle(int _y)
        {
            r = _y;
        }

        public override double CalcArea()
        {
            return Math.Round(r * r * pi);
        }

    }

}

