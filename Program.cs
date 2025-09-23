using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hej och välkommen till OOP Hotell!" );            
            Console.WriteLine("Ange ditt namn: ");
            bool validInput = false;
            string? guestName = null;
            while (!validInput)
            { 
                guestName = Console.ReadLine();
                if (!string.IsNullOrEmpty(guestName))
                {
                    validInput = true;
                }
                else
                {
                    Console.WriteLine("Ange ett giltigt namn");
                }
            }
           

            Console.WriteLine("När vill du checka in? ");
            validInput = false;
            var startDate=DateTime.Now;
            int numberOfDays=0;
            while (!validInput)
            {
                validInput = DateTime.TryParse(Console.ReadLine(), out startDate);                           
                if (!validInput)
                {
                    Console.WriteLine("Ange datum i formatet ÅÅÅÅ-MM-DD");
                }

            } 
            Console.WriteLine("Hur länge vill du stanna? ");
            validInput = false;
            while (!validInput)
            {
                validInput = int.TryParse(Console.ReadLine(), out numberOfDays);

                if (!validInput)
                { 
                    Console.WriteLine("Ange antal dagar i siffror");
                }

            }
            Console.WriteLine($"Ditt namn är {guestName} du vill checka in {startDate:d} och du vill stanna i {numberOfDays} dagar stämmer det? (ja/nej)");

        }
    }   
}