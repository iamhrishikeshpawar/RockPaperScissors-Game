using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;


namespace GuessingNumber
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Rock-Paper-Scissors");
            Console.WriteLine();

            int playerscore = 0;
            int enemyscore = 0;
            Random rand = new Random();

      

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Player score - " + playerscore + " Enemy score - " + enemyscore);
                Console.WriteLine();
                Console.WriteLine("Pls enter R for rock, P for paper and anything else for scissors");
                Console.WriteLine();
                string playerinput = Console.ReadLine();


                if (playerinput != "R" && playerinput != "P" && playerinput != "S")
                {
                    Console.WriteLine("Invalid input, hence defaulting to Scissiors ");
                    Console.WriteLine();
                    playerinput = "S";
                }

                String[] choices = { "R", "P", "S" };
                string enemychoice = choices[rand.Next(0,3)];
                Console.WriteLine("Enemy choice is - {0}",enemychoice);
                Console.WriteLine();

                if  (playerinput == enemychoice)
                {
                    Console.WriteLine("It's a Tie ");
                    Console.WriteLine();
                }
                else if ( (playerinput == "R" && enemychoice == "S") ||
                            (playerinput == "P" && enemychoice == "R") ||
                                (playerinput == "S" && enemychoice == "P"))
                {
                    Console.WriteLine("Player Wins ! ");
                    Console.WriteLine();
                    playerscore++;
                }
                else {
                    Console.WriteLine("Enemy Wins ! ");
                    Console.WriteLine();
                    enemyscore++;
                        }

                

            }
            if (playerscore > enemyscore)
            {
                Console.WriteLine("Hurray You WIN !!!!!!!!!");
                Console.WriteLine();
            }
            else Console.WriteLine("Oh no You LOSE :(");
            Console.WriteLine();


            Console.ReadLine();
        }
    }
}