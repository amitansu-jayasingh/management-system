using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FieldArea
{
    internal class practice0002
    {
        public static void Main(string[] args)
        {
            int[] marks = { 19, 15, 1859, 48498, 7837, 73463, 83, 76367, 76834 };
            int[] mark = new int[6] { 10, 20, 30, 40, 50, 60 };
            
            foreach (int m in mark)
            {
                Console.WriteLine(m);
            }
            Console.WriteLine("*************************");
            Console.WriteLine(marks[4]);
            Console.WriteLine(marks.Length);
            Console.WriteLine(mark.Length);
            Console.WriteLine("*************************");
            foreach (int var in marks)
            {
                Console.WriteLine(var);
            }
            Console.WriteLine("*************************");
            Console.WriteLine("*************************");

            string[] name = new string[4] { "satia", "Madhia", "Situa", "Budhiya" };
            Console.WriteLine(name.Length);
            Console.WriteLine(name[2]);
            foreach(string var in name)
            {
                Console.WriteLine(var);
            }
        }
    }
}
