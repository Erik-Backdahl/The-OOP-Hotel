using TheOOPHotel;
class Endpoints
{
    public static HotelBooking RegisterNewPerson()
    {
        Console.WriteLine("skriv in ditt namn");
        string name = ValidateInput.ValidateString();
        Console.WriteLine("Skriv in din email");
        string email = ValidateInput.ValidateString();
        Console.WriteLine("Skriv in ditt telefonnummer");
        string phoneNumber = ValidateInput.ValidateString();

        var Person = new Person(name, email, phoneNumber);
        return NewGuest(Person);
    }
    public static HotelBooking NewGuest(Person incomingPerson)
    {
        string? guestName = incomingPerson.Name;

        Console.WriteLine("När vill du checka in? ");
        var startDate = ValidateInput.ValidateDateTime();

        Console.WriteLine("Hur länge vill du stanna? ");
        int numberOfDays = ValidateInput.ValidateInt();

        //Console.WriteLine($"Ditt namn är {guestName} du vill checka in {startDate:d} och du vill stanna i {numberOfDays} dagar stämmer det? (ja/nej)");
        return new HotelBooking(guestName, startDate, numberOfDays);
    }
}