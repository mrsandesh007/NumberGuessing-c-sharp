using System;
namespace NumberGuessingGame
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            bool playAgain = true;
            int min = 1;
            int max = 100;
            int guess;
            int number;
            int guesses;
            string response;

            while (playAgain)
            {
                response = "";
                guess = 0;
                guesses = 0;
                number = random.Next(min, max);

                while (guess != number)
                {
                    Console.WriteLine("Guess a number between " + min + " - " + max + " : ");
                    guess = Convert.ToInt32(Console.ReadLine());

                    if (guess > number)
                    {
                        Console.WriteLine(guess + " is too high");
                    }
                    else if (guess < number)
                    {
                        Console.WriteLine(guess + " is too low");
                    }
                    guesses++;
                }
                Console.WriteLine("Number:", +number);
                Console.WriteLine("You win");
                Console.WriteLine("Guesses " + guesses);

                Console.WriteLine("Would you like to play again (Y/N): ");
                response = Console.ReadLine() ?? string.Empty;
                response = response.ToUpper();

                if (response == "Y")
                {
                    playAgain = true;
                }
                else
                {
                    playAgain = false;
                }

            }
            Console.WriteLine();

            Console.WriteLine("Thankks for playing....");
            Console.ReadKey();
        }
    }
}