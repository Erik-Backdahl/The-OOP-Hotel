using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("Hej och välkommen till OOP Hotell! Vänligen gör ett val i menyn:");
                Console.WriteLine("[1] Ny Bokning\n[2] Ändra Bokning\n[3]Sök efter Bokning\n[4] Avsluta");

                //Anropa int-input metod här för felhantering
                string? input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        //Metodanrop för ny bokning
                        break;
                    case "2":
                        //Metodanrop för Ändra Bokning
                        break;
                    case "3":
                        //Metodnrop eller logik för sökning
                        break;
                    case "4":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Felaktig inmatning, försök igen");
                        Console.Clear();
                        break;
                }


            }
        }
    }
}