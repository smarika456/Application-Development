public abstract class Vehicle
{
    // Abstract methods: body chhaina, child le implement garnu parchha
    public abstract void StartEngine();
    public abstract void StopEngine();

    // Concrete method: body chha, child le seedhai paunchha
    public void Display()
    {
        Console.WriteLine("This is a vehicle");
    }
}