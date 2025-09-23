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

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int LengthOfTheStayInDays { get; set; }

        public HotelBooking(string guestName, DateTime startDate, int lengthOfTheStayInDays)
        {
            GuestName = guestName;
            StartDate = startDate;
            LengthOfTheStayInDays = lengthOfTheStayInDays;

        }
        public void CalculateEndDate()
        {
            EndDate = StartDate.AddDays(LengthOfTheStayInDays);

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
        }

        public void CalculateCostOfStay()
        {
            Console.WriteLine($"The cost of your stay is {100 * LengthOfTheStayInDays}");
        }

    }
}
