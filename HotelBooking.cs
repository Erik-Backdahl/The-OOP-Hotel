using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheOOPHotel
{
    public class HotelBooking
    {
        public string GuestName {  get; set; }

        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int LengthOfTheStayInDays { get; set; }

        public HotelBooking(string guestName, DateOnly startDate, int lengthOfTheStayInDays)
        {
            GuestName = guestName;
            StartDate = startDate;
            LengthOfTheStayInDays = lengthOfTheStayInDays;
            EndDate = CalculateEndDate();

        }
        public DateOnly CalculateEndDate()
        {
            return StartDate.AddDays(LengthOfTheStayInDays);

        }
        public void PrintBooking()
        {
            Console.WriteLine($"Name of guest: {GuestName}");
            Console.WriteLine($"Checking at: {StartDate}");
            Console.WriteLine($"Staying for: {LengthOfTheStayInDays} days");
            Console.WriteLine($"Checking out at: {EndDate}");

        }


        public static void DisplayBookings(List<HotelBooking> bookings)
        {
            Console.WriteLine("Välj en bokning");
            for (int i = 0; i < bookings.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {bookings[i].GuestName}");

            }
        }
        public static int SeacrhBookings(List<HotelBooking> bookings)
        {
            bool isSearching = true;
            int input = 0;
            while (isSearching)
            {
                input = ValidateInput.ValidateInt();
                if (input > 0 && input <= bookings.Count + 1)
                {
                    isSearching = false;
                    bookings[input - 1].PrintBooking();

                }
                else
                {
                    Console.WriteLine("Felaktig inmatning, försök igen");
                }

            }
            return input - 1;
        }

        public static void EditBooking(List<HotelBooking> bookings)
        {
            DisplayBookings(bookings);
            int input = SeacrhBookings(bookings);


            bool hasStopped = false;

            while (!hasStopped)
            {
                Console.WriteLine("Vad vill du ändra?\n[1] Namn\n[2] Incheckning\n[3] Antal Dagar\n[4] Inga Fler Ändringar");
                int selection = ValidateInput.ValidateInt();

                switch (selection)
                {
                    case 1:
                        Console.Write("Nytt Namn:");
                        bookings[input].GuestName = ValidateInput.ValidateString();
                        break;
                    case 2:
                        Console.Write("Nytt incheckningsdatum: ");
                        bookings[input].StartDate = ValidateInput.ValidateDateTime();
                        bookings[input].EndDate = bookings[input].CalculateEndDate();
                        break;
                    case 3:
                        Console.Write("Nytt Antal Dagar: ");
                        bookings[input].LengthOfTheStayInDays = ValidateInput.ValidateInt();
                        bookings[input].EndDate = bookings[input].CalculateEndDate();
                        break;
                    case 4:
                        hasStopped = true;
                        break;
                    default:
                        Console.WriteLine("Felaktig inmatning, försök igen");
                        break;
                }

            }
        } 

        public void CalculateCostOfStay()
        {
            Console.WriteLine($"The cost of your stay is {100 * LengthOfTheStayInDays}");
        }

    }
}
