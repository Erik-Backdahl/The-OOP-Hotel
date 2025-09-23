using System;
using TheOOPHotel;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var HotelBooking = new HotelBooking("Johan", DateTime.Now,5);
            HotelBooking.CalculateEndDate();
            HotelBooking.PrintBooking();
        }
    }
}