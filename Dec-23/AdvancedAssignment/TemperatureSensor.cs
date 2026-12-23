namespace AdvancedAssignment;

class TemperatureSensor
{
    public int Temperature { get; private set; }

    public delegate void TemperatureHandler(int temperature);

    public event TemperatureHandler? TemperatureExceeded;

    public void UpdateTemperature(int temperature)
    {
        Temperature = temperature;

        Console.WriteLine("Temperature: " + Temperature);

        if(Temperature > 40)
        {
            TemperatureExceeded?.Invoke(Temperature);
        }
    }
}