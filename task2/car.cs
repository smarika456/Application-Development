public class Car : Vehicle
{
    // Unique field
    public int Seats { get; set; }

    public Car(string brand, int speed, int seats) : base(brand, speed)
    {
        Seats = seats;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();                  // parent ko info pahila
        Console.WriteLine("Seats: " + Seats);  // unique field
    }
}