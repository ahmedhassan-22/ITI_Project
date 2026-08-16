using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace labday5
{

    class program
    {

        static void Main(string[] args)
        {
           
            Fraction f = new Fraction(3,4);
            Fraction f2 = new Fraction(3, 4);
            Fraction copy = f.Copy();
            // 
            Fraction f3 = f + f2;
                 f++;

            Fraction.Print(f + f3);

        }
    }
}


