using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace FieldArea
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Q1();
            //Q2();
            //Q3();
            // Q4();
            // Q5();
            //Q6();
            //Q7();
            //Q8();
        }
        public static void Q1()
        {
            Console.WriteLine("Executing Q1...");
            //Q1.Check if a number is Positive, Negative or Zero
            Console.WriteLine("Enter any integer");
            int num = Convert.ToInt32(Console.ReadLine());
            if (num > 0)
            {
                Console.WriteLine("It's a Positive Integer");
            }
            else if (num < 0)
            {
                Console.WriteLine("It's a Negetive Integer");
            }
            else
            {
                Console.WriteLine("Babe, You just enterd Zero");
            }
            Console.WriteLine("---------------------------------");
            Console.WriteLine();

        }
        public static void Q2()
        {
            Console.WriteLine("Executing Q2...");
            //Q2. Check if a number is Even or Odd

            Console.WriteLine("Enter any number");
            int num = Convert.ToInt32(Console.ReadLine());
            if(num % 2 == 0)
            {
                Console.WriteLine("Its an even number");
            }else if(num == 0)
            {
                Console.WriteLine("Its nither even nor odd ");
            }
            else
            {
                Console.WriteLine("Its a Odd number");
            }
            Console.WriteLine("---------------------------------");
            Console.WriteLine();
        }
        public static void Q3()
        {
            Console.WriteLine("Executing Q3...");
            //Q3. Print numbers from 1 to 10 using loop
            Console.WriteLine("Enter how many numbers you want to print");
            int num = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i <= num; i++)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("---------------------------------");
            Console.WriteLine();
        }
        public static void Q4()
        {
            Console.WriteLine("Executing Q4...");
            //Q4. Print multiplication table of any number
            Console.WriteLine("Enter the number whose table you want");
            int num = Convert.ToInt32(Console.ReadLine());
            for(int p = 1; p <= 10; p++)
            {
                int result = num * p;
                Console.WriteLine(num +" "+"*"+" "+p+" "+"="+" "+result);
            }
            Console.WriteLine("---------------------------------");
            Console.WriteLine();
        }
        public static void Q5()
        {
            Console.WriteLine("Executing Q5...");
            //Q5. Find the largest number among 3 numbers
            Console.WriteLine("Enter 3 numbers with two digits");
            int num1 = Convert.ToInt32(Console.ReadLine());
            int num2 = Convert.ToInt32(Console.ReadLine());
            int num3 = Convert.ToInt32(Console.ReadLine());
            if(num1 > num2  && num1 > num3){
                Console.WriteLine(num1 + "is largest among all three");
            }else if(num2>num1 && num2 > num3)
            {
                Console.WriteLine(num2 + " is largest among all three");
            }
            else
            {
                Console.WriteLine(num3 + " is largest among all three");
            }
            Console.WriteLine("---------------------------------");
            Console.WriteLine();
        }
        public static void Q6()
        {
            Console.WriteLine("Executing Q6...");
            //Q6. Print all even numbers from 1 to 50
            for(int p = 1; p <= 50; p++)
            {
                if(p % 2 == 0)
                {
                    Console.WriteLine(p);
                }
            }
            Console.WriteLine("---------------------------------");
            Console.WriteLine();
        }
        public static void Q7()
        {
            Console.WriteLine("Executing Q7...");
            //Q7. Calculate sum of numbers from 1 to 100
            int result=0;
            Console.WriteLine("Enter the final number, till you want to calculate the sum ");
            int finalNum = Convert.ToInt32(Console.ReadLine());
            for(int p = 1; p <= finalNum; p++)
            {
              result = result + p;
            }
            Console.WriteLine("total sum is : "+result);
            Console.WriteLine("---------------------------------");
            Console.WriteLine();
        }
        public static void Q8()
        {
            Console.WriteLine("Executing Q8...");
            //Q8. Check if a number is Prime or Not
            int num1 = Convert.ToInt32(Console.ReadLine());
            for(int p = 2; p <= num1 - 1; p++)
            {
                if (num1 % p == 0)
                {
                    Console.WriteLine("Its not a Prime number");
                }
                else
                {
                    Console.WriteLine("Its a prime number");
                }
            }
        }
    }


 
}
