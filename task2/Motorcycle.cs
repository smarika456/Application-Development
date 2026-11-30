public class Motorcycle : Vehicle
{
    // Unique field
    public bool HasSidecar { get; set; }

    public Motorcycle(string brand, int speed, bool hasSidecar) : base(brand, speed)
    {
        HasSidecar = hasSidecar;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("Has Sidecar: " + HasSidecar);
    }
}