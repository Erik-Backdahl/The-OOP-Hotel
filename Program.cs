using System;
using TheOOPHotel;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isRunning = true;
            List<HotelBooking> bookings = new List<HotelBooking>();

            while (isRunning)
            {
                Console.WriteLine("Hej och välkommen till OOP Hotell! Vänligen gör ett val i menyn:");
                Console.WriteLine("[1] Ny Bokning\n[2] Ändra Bokning\n[3] Sök efter Bokning\n[4] Avsluta");

                //Anropa int-input metod här för felhantering
                int input = ValidateInput.ValidateInt();

                switch (input)
                {
                    case 1:
                        bookings.Add(Endpoints.RegisterNewPerson());
                        break;
                    case 2:
                        HotelBooking.DisplayBookings(bookings);
                        break;
                    case 3:
                        HotelBooking.DisplayBookings(bookings);
                        HotelBooking.SeacrhBookings(bookings);
                        break;
                    case 4:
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