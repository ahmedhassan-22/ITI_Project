using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;



namespace labday44
{
    #region Struct && Enum
    //struct Departemnt
    //{
    //  public  string Name;
    //  public  int Id;

    //}
    //enum Gender
    //{
    //     Male,
    //     Female
    //}
    //struct Employee
    //{
    //    public int Id;
    //    public string Name;
    //    public int Age;
    //    public String Adress;
    //    public Departemnt Dep;
    //    public Gender gen;
    //}
    #endregion
    class program
    {

        static void Main(string[] args)
        {
            
           student stu = new student();
            Console.Write("Enter Your Name :   ");
            stu.Name = Console.ReadLine() ?? "";
            Console.WriteLine(stu.Name);
            Console.Write("Enter Your Age :   ");
            stu.Age = int.Parse(Console.ReadLine() ?? "");
            try
            {
                Console.WriteLine(stu.Age);
            }
            catch (Exception e)
            {
                Console.WriteLine($"{e.Message}");
            }
            stu.Grade = new int[5];
            Console.Write("Enter Your password : ");
            stu.Pass = Console.ReadLine() ?? "";
            try
            {
                Console.WriteLine(stu.Pass);
                Console.WriteLine("Done");

            }
            catch (Exception ex) { Console.WriteLine($"{ex.Message}"); }
            Console.Write("Enter your username: ");
            string username = Console.ReadLine() ?? "";
            try
            {
                Console.WriteLine("New password: " + stu.Forgetpass(username));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            #region Struct && Enum
            //Employee emp;
            //emp.Id = 332454;
            //emp.Name = "Ahmed";
            //emp.Dep.Name = "Hassan";
            //emp.gen = Gender.Male;

            //Console.WriteLine(emp.gen);
            #endregion
        }
    }
}


