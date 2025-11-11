namespace Calculator_App
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello user and welcome to my app! In this app you will able to perform operations like a real calculator. First thing first, how should I call you?");
            Console.WriteLine("Enter your name please: ");
            string userName = Console.ReadLine();



            Console.WriteLine($"Welcome {userName}! Let's start calculating!");
            Console.WriteLine("Write a number, press enter, then write an operator and press enter. Simple as that, I will do the math for you!");
            int number;
            char logicalOperator;



            do
            {
                number = Convert.ToInt32(Console.ReadLine());
                logicalOperator = Convert.ToChar(Console.ReadLine());

                if (logicalOperator == '+') 
                {
                  
                }
                else if (logicalOperator == '-')
                {
                }
                else if (logicalOperator == '*')
                {
                }
                else if (logicalOperator == '/')
                {
                }
                else
                {
                    Console.WriteLine("Invalid operator! Please use +, -, * or /.");
                }

            } while () { }
        }
    }
}
