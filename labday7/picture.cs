using labday7;
using System;
using System.Collections.Generic;
using System.Text;

namespace labday7
{
    
    class Picture
    {
       public Shape[] shapes
       {
            set
            {
                for (int i = 0; i < shapes.Length; i++)
                {
                    shapes[i] = value[i];
                }
            }
            get {  return shapes; }
       }

       public double calctotalAreas(Shape[] shapes)
       {
            double sum = 0;
            for (int i = 0; i < shapes.Length; i++)
            {
                sum += shapes[i].CalcArea();
            }
            return sum;
       }
    }
}

