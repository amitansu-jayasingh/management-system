using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace FieldArea
{
    internal class Loops
    {
        public static void Main(string[] args)
        {
            //Q1();
            //Q2();
            //Q3();
            Q4();


        }
        public static void Q1()
        {
            //Print Numbers 10 to 1
            
            for(int i = 10; i > 0; i--)
            {
                Console.WriteLine(i);
            }

        }
        public static void Q2() {
            //Reverse number from 20
           for(int i = 20;i >= 0; i--)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }
        }
        public static void Q3() {
            //Reverse Multiples of 5 from 50
            for(int i = 50; i >= 0; i=i-5)
            {
                Console.WriteLine(i);
            }
        }
        public static void Q4()
        {   //Reverse Sum
            int sum = 0;
            Console.Write("Enter the number : ");
            int n = Convert.ToInt32(Console.ReadLine());
            for(int i = n; i >= 0; i--)
            {
                sum = sum + i;
            }
            Console.WriteLine(sum);
        }
    }
}
