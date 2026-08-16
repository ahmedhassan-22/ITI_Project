using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace labday44
{
    class student
    {
        string name;
        int age;
        int[] grade;
        string pass;
        string username;
        public string Name
        {
            get { return name; } 
            set
            {
                if(value.Length >= 5)
                { name= value;  }
                else
                { Console.WriteLine(" Please Enter your Name Great Than 5 "); }
            }
        }
        public int Age
        {
            get{ return age; }
            set
            {
                if (value >= 20)
                { age = value; }
                else
                {
                    Console.WriteLine(" Sorry Your Age less than 20 ");
                }
            }
        }
        public string Address { get; set; }

        public int[] Grade
        {
            get { return grade; }
            set
            {
                int[] arr = value;
                for (int i = 0; i < value.Length; i++)
                {
                    Console.Write($" Enter Grade {i + 1} :  ");
                    arr[i] = int.Parse(Console.ReadLine() ?? "");
                    grade = value;
                }
            }
        }
        public string UserName 
        {
            get
            { return name + age; } 
        }
        public string Pass
        {
            get; 
            set 
            {
                if (value.Length >= 8)
                 pass = value; 
                else
                { throw new Exception("the Password must be great than or equal 8"); }
            }
        }

        public string RamdomPassword(int length)
        {
            string capital = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string small = "abcdefghijklmnopqrstuvwxyz";
            string Nu = "!@#$%^&*()/+=-_<>:' '.,~{}[]|'\'";
            string nums = "0123456789";
            string chars = capital + small + Nu + nums;
            string password = "";
            while (length-- > 0)
            {
                password += chars;
            }
            return password;
        }
        public string Forgetpass(string _username)
        {
            
            if (username == _username)
            {
                return RamdomPassword(10);
            }
            else
            throw new Exception("Wrong Username !!");
        }
      
    }
}


