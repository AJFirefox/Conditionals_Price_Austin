namespace Conditionals_Price_Austin
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ask user for a whole number
            Console.Write("Enter a whole number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            // Check if positive or negative
            if (number >= 0)
            {
                Console.WriteLine(number + " is positive.");
            }
            else
            {
                Console.WriteLine(number + " is negative.");
            }

            // Check if even or odd
            if (number % 2 == 0)
            {
                Console.WriteLine(number + " is even.");
            }
            else
            {
                Console.WriteLine(number + " is odd.");
            }

            // Create two more whole numbers
            int num2 = 15;
            int num3 = 27;

            // Find the largest number
            int largest = number;

            if (num2 > largest)
            {
                largest = num2;
            }

            if (num3 > largest)
            {
                largest = num3;
            }

            Console.WriteLine("\nThe largest of " + number + ", " + num2 + ", and " + num3 + " is: " + largest);

            // Ask for a grade
            Console.Write("\nEnter a grade (A, B, C, D, F): ");
            char grade = Char.ToUpper(Console.ReadKey().KeyChar);

            Console.WriteLine();

            // Switch statement for grade description
            switch (grade)
            {
                case 'A':
                    Console.WriteLine("Superior");
                    break;

                case 'B':
                    Console.WriteLine("Very Good");
                    break;

                case 'C':
                    Console.WriteLine("Average");
                    break;

                case 'D':
                    Console.WriteLine("Below Average");
                    break;

                case 'F':
                    Console.WriteLine("Fail");
                    break;

                default:
                    Console.WriteLine("Invalid grade.");
                    break;
            }

        }
    }
}
