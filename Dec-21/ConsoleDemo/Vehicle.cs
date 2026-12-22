namespace ConsoleDemo;

public class Vehicle
{
    public int RegistrationNo { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Speed { get; set; }
    public void Accelerate(int value)
    {
        if (value > 0)
        {
            Speed += value;
        }
    }

    public void Brake(int value)
    {
        if (value > 0)
        {
            Speed -= value;

            if (Speed < 0)
            {
                Speed = 0;
            }
        }
    }

    public void DisplayDetails()
    {
        Console.WriteLine($"Registration Number: {RegistrationNo}");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Model: {Model}");
        Console.WriteLine($"Speed: {Speed} km/h");
    }
}
