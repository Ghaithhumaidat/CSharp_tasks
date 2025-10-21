using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_tasks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            string readFromUser = Console.ReadLine();
            Console.WriteLine($"{readFromUser}\n");

            //2
            double myDouble = 3.145875965;
            Console.WriteLine(myDouble);
            string myStr = "Hi my name Ghaith";
            Console.WriteLine(myStr);
            char myChar = 'R';
            Console.WriteLine(myChar);
            bool myBool = false;
            Console.WriteLine(myBool);
            int myInt = 2027;
            Console.WriteLine(myInt);
            const int myConst = 1;
            Console.WriteLine($"{myConst}\n");

            //3
            string[] car = new string[] { "Mercedes" , "Chrysler" , "Mazerati" };
            for (int i = 0; i < car.Length ; i++ )
            {
                Console.WriteLine($"{car[i]}\n");
            }

            //4
            Console.Write("Input your firstname : ");
            string firstName = Console.ReadLine();
            Console.Write("Input your lastname : ");
            string lastName = Console.ReadLine();
            Console.Write("Input your year of birth : ");
            int yearOfBirth = int.Parse( Console.ReadLine() );
            Console.WriteLine($"\n {firstName} {lastName} {yearOfBirth}");

            //5
            Console.Write("\nEnter array length :");
            int arrayLength = int.Parse( Console.ReadLine() );
            int [] array = new int[arrayLength];
            for (int i = 0; i < arrayLength; i++)
            {

                Console.Write($"\nEnter any number in index {i} : ");
                array[i] = int.Parse(Console.ReadLine());

            }

            Console.Write("\nYour input was : ");

            for (int i = 0; i < arrayLength; i++)
            {

                Console.Write($" {array[i]} ");

            }

        }
    }
}
