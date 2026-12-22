namespace OOPAssignments;

public class Vehicle
{
    public int VehicleNumber { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }

    public Vehicle(int vNo,string brand, string model)
    {
        VehicleNumber=vNo;
        Brand=brand;
        Model=model;
    }

    public virtual void Start()
    {
        Console.WriteLine("Vehicle starts");
    }
}

class Car: Vehicle
{
    public int NumberOfDoors { get; set; }

    public Car(int vNo,string brand, string model, int noOfD): base(vNo, brand, model)
    {
        NumberOfDoors=noOfD;
    }
    public override void Start()
    {
        Console.WriteLine("Car engine started");
    }
}


class Bike: Vehicle
{
    public int EngineCapacity { get; set; }

    public Bike(int vNo,string brand, string model, int engCap): base(vNo, brand, model)
    {
        EngineCapacity=engCap;
    }
    public override void Start()
    {
        Console.WriteLine("Bike engine started");
    }
}
class Bus : Vehicle
{
    public int SeatingCapacity { get; set; }

    public Bus(int vNo,string brand, string model, int seatCap): base(vNo, brand, model)
    {
        SeatingCapacity=seatCap;
    }
    public override void Start()
    {
        Console.WriteLine("Bus engine Started");
    }
}
