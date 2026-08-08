using System;
using System.Collections.Generic;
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
        static void Main(string[] args)
        {
            #region Lab Day Two
            // 1.Print Multiples of num 4 from 0 to 100[for loop] مضاعفات الرقم 4
            for (int i = 4; i <= 100; i = i + 4)
            {
                Console.WriteLine(i);
            }
            // 2.Calculate multiplication of 10 numbers givin by user[for loop].
            for (int i = 1; i <= 10; i++)
            {
                Console.Write("Enter the num : ");
                int X = int.Parse(Console.ReadLine());
                Console.WriteLine($"{X} * {X} = {X * X}");
            }
            // 3.Print ASCII code for all char from 0 - 255[for loop]  
            for (int Ascii = 0; Ascii <= 255; Ascii++)
            {
                Console.WriteLine((char)Ascii);
            }
            // 4.Get numbers from user until total reaches 100[while]  3  50 37 20
            int sum = 0;
            while (sum <= 100)
            {
                Console.Write("Enter your num : ");
                int X = int.Parse(Console.ReadLine());
                sum += X;
                Console.WriteLine(sum);
                sum++;
            }
            //5.Print ASCII code a char from user until user press x do while
            char Ascii2;
            do
            {
                Console.Write("Enter Char : ");
                Ascii2 = char.Parse(Console.ReadLine());
                Console.WriteLine((int)Ascii2);
            } while (Ascii2 != 'x');
            // 6.Print simple menu again inside do while.
            int A = 0;
            do
            {
                Console.WriteLine("Add");
                Console.WriteLine("Edite");
                Console.WriteLine("Disblay");
                Console.WriteLine("Exit");
                Console.Write("Enter The Num :  ");
                A = int.Parse(Console.ReadLine());
                switch (A)
                {
                    case 1:
                        Console.WriteLine("Add");
                        break;
                    case 2:
                        Console.WriteLine("Edit");
                        break;
                    case 3:
                        Console.WriteLine("Display");
                        break;
                    default:
                        Console.WriteLine("Exit");
                        break;
                }
            } while (A != 4);

            //1 - Write a program to get sum of 1 student grades and get average and Greatest num then print message if "Success" or "Fail"

            Console.Write("Enter Size of array: ");
            int size = int.Parse(Console.ReadLine());
            int[] grade = new int[size];
            int sum3 = 0;
            for (int i = 0; i < grade.Length; i++)
            {
                Console.Write($"Enter grade {i + 1}: ");
                grade[i] = int.Parse(Console.ReadLine());
                sum += grade[i];
            }
            Console.WriteLine($"Greatest : ");
            Console.WriteLine($"Gread Sum = {sum}");
            int Average = sum / size;
            Console.WriteLine($"Grade Average = {Average}");
            if (Average >= 50)
                Console.WriteLine("Success");
            else
                Console.WriteLine("fail");

            // 2 - For 1D array , Try Resize 

            Console.Write("Enter Size of array: ");
            int size1 = int.Parse(Console.ReadLine());
            int[] grades = new int[size];
            for (int i = 0; i < grades.Length; i++)
            {
                Console.Write($"Enter grade {i + 1}: ");
                grades[i] = int.Parse(Console.ReadLine());
            }
            int[] Arr = new int[size + 3];
            for (int i = 0; i < grade.Length; i++)
            {
                Console.Write($"Enter grade {i + 1}: ");
                Arr[i] = int.Parse(Console.ReadLine());
                Arr[i] = grades[i];
            }
            grades = Arr;
            Console.WriteLine(Arr[0]);
            // 2 - For 1D array ,  Delete by Shifting
            int[] arr = new int[3];
            Console.WriteLine("Enter 3 Numbers in Array : ");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write($"Enter Number {i + 1}: ");
                arr[i] = int.Parse(Console.ReadLine());
            }
            int temp;
             for (int i = 0; i < arr.Length - 1; i++)
            {
                temp = arr[i];
                    arr[i] = arr[i + 1];
                arr[i + 1] = temp;
            }
            int[] Array = arr;
            for(int i = 0; i < Array.Length-1;i++)
            {
                Console.WriteLine(Array[i]);
            }
            #endregion

            }
    }
}

