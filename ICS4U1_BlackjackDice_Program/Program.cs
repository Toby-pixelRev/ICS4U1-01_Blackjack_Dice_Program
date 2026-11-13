using System;

namespace ICS4U1_BlackjackDice_Program
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("                      Blackjack: The Program :D");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("*******************************************************************");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("*******************************************************************");
            Console.WriteLine("Welcome to Blackjack: The Program. Type in your username and let's begin :3");
            string username = Console.ReadLine();
            Console.ReadKey();
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("                      Blackjack: The Program :D");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("*******************************************************************");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("*******************************************************************");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Welcome " + username + "! How many rolls do want to do want to do?");
            int rollsnumber;
            bool proper = int.TryParse(Console.ReadLine(), out rollsnumber);
            while (proper == false)
            {
                Console.WriteLine("Please enter in a real number.");
                proper = int.TryParse(Console.ReadLine(), out rollsnumber);
            }
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("                      Blackjack: The Program :D");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("*******************************************************************");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("*******************************************************************");
            Console.ForegroundColor = ConsoleColor.White;
            Random box = new Random();
            int usertotal = 0;
            int dealertotal = 0;
            for (int i = 1; i <= rollsnumber; i++)
            {
                int num = box.Next(1, 9);
                Console.WriteLine(num);
                usertotal = usertotal + num;
            }
            dealertotal = box.Next(15, 23);
            Console.WriteLine(username + "'s total is" + usertotal);
            Console.WriteLine("The dealer's total is" + usertotal);
            if (usertotal > dealertotal && usertotal < 22)
            {
                Console.WriteLine("Congratulations!!! You won the game" + username + "!");
            }

            else if (usertotal < dealertotal && usertotal < 22)
            {
                Console.WriteLine("Awww... the dang dealer won the game... Don't worry though, you'll better next time" + username + "!");
            }

            else if (usertotal == dealertotal && usertotal < 22)
            {
                Console.WriteLine("Awww... the dang dealer won the game... Don't worry though, you'll better next time" + username + "!");
            }

            else
            {
                Console.WriteLine("Awww... the dang dealer won the game... Don't worry though, you'll better next time" + username + "!");
            }
        }
    }
}
