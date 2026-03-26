using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace FieldArea
{
    internal class Practice0001
    {
        static void Main(String[] args)
        {
            //practice01();
            //practice02();
            practice03();

        }
        public static void practice01(){
            /* 
             Build a Professor Registration Form for the college system.
             Ask the user to enter:

             Professor Name
             Subject they teach
             Department
             Years of Experience (whole number)
             Monthly Salary (decimal)
             */
            Console.WriteLine("Enter Professor name ??");
            string ProfName= Console.ReadLine();
            Console.WriteLine("What subject they teach ??");
            string TeachSub = Console.ReadLine();
            Console.WriteLine("Department name ??");
            string Department = Console.ReadLine();
            Console.WriteLine("Years of experience ??");
            int exp = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Monthly salary ??");
            double salary = Convert.ToDouble(Console.ReadLine());


            Console.WriteLine("The User details are saved ");
            Console.WriteLine($"Professor name is :{ProfName}");
            Console.WriteLine($"Subject they teach :{TeachSub}");
            Console.WriteLine($"Their Department name : {Department}");
            Console.WriteLine($"{exp} years of experience");
            Console.WriteLine($"Monthly Salary is : {salary}");

        }
        public static void practice02() {
            /*

              ## 📝 Practice Time!

              Write a program that:

              . Asks the user to enter a **student's name**
              . Asks for **marks obtained** (int)
              . Asks for **total marks** (int)
              . Asks for **fees paid** (double)
              . Asks for **total fees** (double)

              Then calculate and display:
             */
            Console.Write("Enter your name : ");
            string studentname = Console.ReadLine();
            Console.Write("Enter the marks you obtained : ");
            int obtainedMark = Convert.ToInt32(Console.ReadLine());
            Console.Write("What is total mark ? ");
            int totalMark = Convert.ToInt32(Console.ReadLine());
            Console.Write("fees you paid : ");
            double feesPaid = Convert.ToDouble(Console.ReadLine());
            Console.Write("What is total fees ?? ");
            double totalFees = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("=== Student Report ===");
            Console.WriteLine($"Name is : {studentname}");
            Console.WriteLine($"Marks Obtained : {obtainedMark}");
            Console.WriteLine($"Total mark : {totalMark}");
            double markInPercent = ((double)obtainedMark / totalMark) * 100;
            Console.WriteLine($"Marks in Percentage : {markInPercent}%");
            Console.WriteLine($"Total Fees : {totalFees}");
            Console.WriteLine($"Fees Paid : {feesPaid}");
            double remainingFee = (totalFees - feesPaid);
            Console.WriteLine($"You have {remainingFee} fee remaining");
            bool isPass = obtainedMark >= 50;
            Console.WriteLine($"passed? {isPass}");
        }
        public static void practice03() {
            /* ## 📝 Practice — College Admission Eligibility Checker

 Write a program that asks the user to enter:
 - Student Name
 - Marks obtained in entrance exam (out of 100)
 - Age

 Then display the result based on these rules:

 | Condition | Output |
 |---|---|
 | Marks >= 85 | `"Admitted to CS Department"` |
 | Marks >= 70 | `"Admitted to IT Department"` |
 | Marks >= 50 | `"Admitted to Commerce Department"` |
 | Marks < 50 | `"Not Eligible for Admission"` |

 **Also check:**
 - If admitted AND age is between 17 and 25 → print `"Age criteria met ✓"`
 - If admitted BUT age is outside that range → print `"Age criteria not met ✗"`*/

            Console.Write("Enter your name : ");
            string studentName = Console.ReadLine();
            Console.Write("Enter the Marks You Obtained : ");
            int marksObtained = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter your age : ");
            int studentAge = Convert.ToInt32(Console.ReadLine());

            if(marksObtained >= 85)
            {
                Console.WriteLine("Admitted to CS Department");
            }else if(marksObtained >= 70)
            {
                Console.WriteLine("Admitted to IT Department");
            }else if(marksObtained >= 50)
            {
                Console.WriteLine("Admitted to Commerce Department");
            }
            else
            {
                Console.WriteLine("Not Eligible For Admission");
            }
            if (marksObtained >= 50)
            {
                Console.WriteLine($"Age Criteria {(studentAge >= 17 && studentAge <= 25 ? "Met" : "Does not Met")}");
            }
        }
    }
}
