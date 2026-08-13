using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace ITI
{
    class program
    {
       static int[,] Filldata()
        {
            int[,] Arr = new int[3, 2];
            for(int row = 0; row< Arr.GetLength(0);row++)
            {
                for(int col = 0; col < Arr.GetLength(1); col++)
                {
                    Console.WriteLine($"Enter Student {row + 1} : Enter grade {col + 1}");
                    Arr[row, col] = int.Parse(Console.ReadLine()??"");
                }
            }
            return Arr;
        }
        static void Printdata(int[,] Arr)
        {
            for(int row = 0; row < Arr.GetLength(0);row++)
            {
                for(int col = 0; col < Arr.GetLength(1);col++)
                {
                    Console.WriteLine(Arr[row, col]);
                }
            }
        }
        static void SumColByCol(int[,] Arr)
        { 
          for(int row = 0; row < Arr.GetLength(0); row++)
            {
                int sum = 0;
                for(int col = 0; col < Arr.GetLength(1); col++)
                {
                    sum += Arr[col, row]; 
                }
                Console.WriteLine(sum);
            }
        }
        static void AddData(int[,] Arr, int StudentIndex)
        {
            Console.WriteLine($"Enter student {StudentIndex + 1}");
            for (int col = 0; col < Arr.GetLength(1); col++)
            {
                Console.Write($"Enter Grade {col + 1} : ");
                Arr[StudentIndex, col] = int.Parse(Console.ReadLine()??"");
            }
        }
        static void Edite(int[,] Arr,int StudentId)
        {
            for (int col = 0;col < Arr.GetLength(1);col++)
            {
                Console.Write($"Enter New Grade {col + 1} : ");
                Arr[StudentId,col] = int.Parse(Console.ReadLine()??"");
            }
        }
        static void Delete(int[,] Arr, int StudentId)
        {
          
            for (int row = 0; row < Arr.GetLength(0)  ; row++)
            {
                if (row == StudentId  )
                    for (int col = 0; col < Arr.GetLength(1) -1 ; col++)
                {
                        Arr[StudentId, col] = Arr[StudentId + 1, col];                       
                       
                    }
            }
        }
        static void Display(int[,] Arr, int StudentIndex)
        {
            for (int row = 0; row < Arr.GetLength(0); row++)
            {
                Console.WriteLine($"Enter student {row + 1}");
                for (int col = 0; col < Arr.GetLength(1); col++)
                {
                    Console.Write($"Grade is {col + 1} : ");
                    Console.WriteLine(Arr[row, col]);
                }
            }
        }
        static void Main(string[] args)
        {
            //int[,] res = Filldata();
            //Printdata(res);
            //SumColByCol(res);

            int[,] Arr = new int[3, 2];
            int input, student = 0;
            do
            {
                Console.WriteLine("1- AddData ");
                Console.WriteLine("2- Edite ");
                Console.WriteLine("3- Delete ");
                Console.WriteLine("4- Display ");
                Console.WriteLine("5- Exite ");
                Console.WriteLine();
                Console.Write("Enter Num : ");
                input = int.Parse(Console.ReadLine()??"");
                Console.WriteLine();
                switch (input)
                {
                    case 1:
                        AddData(Arr, student);
                        student++;
                        Console.WriteLine("Done");
                        Console.WriteLine();
                        break;
                    case 2:
                   
                        Console.Write($"Enter Student ID To Edit : ");
                      int  id = int.Parse(Console.ReadLine()??"");
                        if ( id == student) 
                        Edite(Arr, id - 1);
                        Console.WriteLine("Done");
                        Console.WriteLine();
                        break;
                    case 3:
                        Console.Write($"Enter Student ID To Delete: ");
                         id = int.Parse(Console.ReadLine() ?? "");
                        if (id >= 1 && id <= student)
                        {
                            Delete(Arr, id - 1);
                            student--;
                            Console.WriteLine("Done");
                        }
                        else
                        {
                            Console.WriteLine("Invalid Student ID.");
                        }

                        Console.WriteLine();
                        break;
                    case 4:
                        Display(Arr, student);
                        Console.WriteLine("Done");
                        Console.WriteLine();
                        break;
                    case 5:
                        Console.WriteLine("Exite");
                        break;
                    default:
                        Console.WriteLine("Please Enter Num of input ");
                        Console.WriteLine();
                        break;
                }

            } while (input != 5);


        

}
    }
}