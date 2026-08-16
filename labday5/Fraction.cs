using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace labday5
{
    class Fraction
    {
        int den;
        int num;

        public Fraction()
        {
            num = 1;
            den = 1;
        }
        public Fraction(int numerator, int denominator)
        {
          
            num = numerator;
            den = denominator;
        }
       
        public Fraction Copy()
        {
            Fraction res = new Fraction();
            res.num = this.num;
            res.den = this.den;
            return res;
        }
        public static Fraction operator +(Fraction n, Fraction d)
        {
            Fraction res = new Fraction();
            res.den = n.den + d.den;
            res.num = n.num + d.num;
            return res;
        }
        public static Fraction operator ++(Fraction f)
        {
            Fraction res = new Fraction();
            res.den = f.den + 1;
            res.num = f.num + 1;
            return res;
        }
        public static bool operator == (Fraction n, Fraction d)
        { 
            return n.num == n.den && d.num == d.den;
        }
        public static bool operator !=(Fraction n, Fraction d)
        {
            return n.num != n.den && d.num != d.den;
        }

        public static void Print(Fraction n)
        {
            Console.WriteLine($"{n.num} / {n.den}");
        }
    }
}
