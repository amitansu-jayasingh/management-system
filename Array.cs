using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FieldArea
{
    internal class Array
    {
        public static void Main(string[] args)
        
        {
            //arraySyntax();
            //Q1();
            //Q2();
            //Q3();
        }
        public static void arraySyntax()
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
            foreach (string var in name)
            {
                Console.WriteLine(var);
            }
        }
        public static void Q1()
        {
            //Q1 — Store names of 5 college departments in an array and print them using foreach.
            string[] departments = new string[5] { "CS", "Civil", "Mech", "IT", "Elec" };
            foreach(string var in departments)
            {
                Console.WriteLine(var);
            }

        }
        public static void Q2()
        {
            /*Q2 — Basic
            Ask user to enter marks of 5 subjects.
            Display:

            All marks
            Total
            Average
            Highest mark
            Lowest mark
            Use both manual way (for loop) AND built-in way (.Max() .Min() .Sum() .Average()) 
             */
            int totalMark = 0;
            double averageMark;
            string[] subjects = new string[5] {"Odia","English","Mathematics","Science","Geography"};
            int[] marks = new int[5];
            Console.WriteLine($"Enter marks for each subject : ");
            for (int var = 0; var < subjects.Length; var++)
            {
                Console.Write($"{subjects[var]} : ");
                marks[var] = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("                           ");
            Console.WriteLine("All marks are here ");
            for (int var = 0; var < subjects.Length;var++)
            {
                Console.WriteLine($"For {subjects[var]} Mark is : {marks[var]}");
                totalMark = totalMark + marks[var];
            }
            Console.WriteLine("                           ");
            Console.WriteLine($"Total Mar is : {totalMark}");
            averageMark=(double)totalMark/marks.Length;
            Console.WriteLine($"Average mark is : {averageMark}");

            int highest = marks[0];
            int lowest = marks[0];
            for (int var = 0; var < marks.Length; var++) {
                if (marks[var] > highest) {
                    highest = marks[var];
                }
                if (marks[var] < lowest)
                {
                    lowest = marks[var];
                }
            }
            Console.WriteLine($"Highest mark is : {highest}");
            Console.WriteLine($"Lowest mark is : {lowest}");
            Console.WriteLine("                           ");
            Console.WriteLine("In built-in way----- ");
            Console.WriteLine("                           ");
            Console.WriteLine($"Total mark is : {marks.Sum()}");
            Console.WriteLine($"Average mark is : {marks.Average()}");
            Console.WriteLine($"Highest mark is : {marks.Max()}");
            Console.WriteLine($"Lowest mark is : {marks.Min()}");
        }
        public static void Q3() {
            //Ask user to enter n student names and marks.
            //Sort marks in descending order and display the top 3 students.
            Console.Write("How many students are there : ");
            int n = Convert.ToInt32(Console.ReadLine());
            string[] name = new string[n];
            int[] marks = new int[n];
            for (int var = 0; var < n;var++)
            {
                Console.WriteLine($"Enter name of student : {var + 1}");
                    name[var] = Console.ReadLine();
                Console.WriteLine($"Enter mark of student : {var + 1}");
                    marks[var] = Convert.ToInt32(Console.ReadLine()); 
            }
            for(int var = 0; var < n; var++)
            {
                for(int var2 = var+1; var2 < n; var2++)
                {
                    if (marks[var] < marks[var2])
                    {
                        int temporary = marks[var];
                        marks[var] = marks[var2];
                        marks[var2] = temporary;

                        string temporary2 = name[var];
                        name[var] = name[var2];
                        name[var2] = temporary2;
                    }

                }
            }
            Console.WriteLine("After sorting the array here is the sorted form in descending order : ");
            foreach(int var in marks)
            {
                Console.WriteLine(var);

            }
            Console.WriteLine(" The top 3 Students are : ");
            for (int var =0; var < 3;var++)
            {
                Console.WriteLine(name[var]);
            }

        }


    }
}

