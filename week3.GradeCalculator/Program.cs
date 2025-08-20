using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week3.GradeCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ask the user to enter number of students
            Console.WriteLine("How many students are in your class?");
            int numberOfStudents = int.Parse(Console.ReadLine());
            //Create an array to hold the grades
            int[] grades = new int[numberOfStudents];
            //Loop to get each student's grade
            for (int i = 0; i < numberOfStudents; i++)
            {
                Console.WriteLine($"Enter the grade for student {i + 1}:");
                grades[i] = int.Parse(Console.ReadLine());
            }
            //Calculate the average grade
            double averageGrade = grades.Average();
            //Assign letter grade based on average
           switch (averageGrade)
            {
                case var grade when grade >= 90:
                    Console.WriteLine($"The average grade is {averageGrade}, which is an A.");
                    break;
                case var grade when grade >= 80:
                    Console.WriteLine($"The average grade is {averageGrade}, which is a B.");
                    break;
                case var grade when grade >= 70:
                    Console.WriteLine($"The average grade is {averageGrade}, which is a C.");
                    break;
                case var grade when grade >= 60:
                    Console.WriteLine($"The average grade is {averageGrade}, which is a D.");
                    break;
                default:
                    Console.WriteLine($"The average grade is {averageGrade}, which is an F.");
                    break;
            }
            //Wait for user to acknowledge the result

            Console.WriteLine("Press any key to exit.");
        }
    }
}
