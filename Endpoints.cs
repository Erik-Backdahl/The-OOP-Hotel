using TheOOPHotel;
class Endpoints
{
    public static HotelBooking NewGuest()
    {
        Console.WriteLine("Ange ditt namn: ");
        string? guestName = ValidateInput.ValidateString();

        Console.WriteLine("När vill du checka in? ");
        var startDate = ValidateInput.ValidateDateTime();

        Console.WriteLine("Hur länge vill du stanna? ");
        int numberOfDays = ValidateInput.ValidateInt();

        Console.WriteLine($"Ditt namn är {guestName} du vill checka in {startDate:d} och du vill stanna i {numberOfDays} dagar stämmer det? (ja/nej)");
        return new HotelBooking(guestName, startDate, numberOfDays);
    }
}