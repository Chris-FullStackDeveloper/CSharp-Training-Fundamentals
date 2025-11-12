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
            int number1;
            int number2;
            string logicalOperator;
            int result = 0;
            short token = 0;

            //Scrive il primo numero
            number1 = Convert.ToInt32(Console.ReadLine());

            while (true)
            {

                //Scrive l'operatore
                logicalOperator = Console.ReadLine();

                char op = logicalOperator.Trim()[0]; ; // prendi il primo carattere
                if (op == '=')
                    break;

                //Scrive il secondo numero
                number2 = Convert.ToInt32(Console.ReadLine());


                token++;

                if (logicalOperator == "+")
                {
                    if (token > 1) { number1 = 0; }
                    result = number1 + number2 + result;
                }
                else if (logicalOperator == "-")
                {
                    if (token > 1) { number1 = 0; }
                    result = number1 - number2 + result;
                }
                else if (logicalOperator == "*")
                {
                    if (token > 1) 
                    { 
                        result = result * number2;
                        continue;
                    }
                    result = number1 * number2;
                }
                else if (logicalOperator == "/")
                {
                    if (token > 1) { number1 = 0; }
                    result = number1 + number2 + result;
                }
                //else if (logicalOperator == '=')
                //{
                //    return;
                //}
                else
                {
                    Console.WriteLine("Invalid operator! Please use +, -, * or /.");
                }

            }
            Console.WriteLine($"The result is: {result}");
        }
    }
}
