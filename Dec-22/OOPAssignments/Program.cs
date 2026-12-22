using OOPAssignments;
class Program
{
    public static void Main(string[] args)
    {
        //PATIENT
        // Patient p1=new Patient(101,"Mythri",18,10,1000);
        // Patient p2=new Patient();
        // p2.PatientId=102;
        // p2.Name="Harsh";
        // p2.Age=20;
        // p2.NumberOfDays=5;
        // p2.ChargePerDay=1000;
        // p1.DisplayDetails();
        // p2.DisplayDetails();




        //INVENTORY
        // Inventory i1=new Inventory();
        // i1.ItemId=101;
        // i1.ItemName="Laptop";
        // i1.AddStock(20);
        // i1.RemoveStock(30);
        // i1.DisplayStock();
        // i1.AddStock(-10);
        // i1.RemoveStock(10000);






        //VEHICLE
        // Vehicle[] vehicles=new Vehicle[3];
        // vehicles[0] = new Car(101, "Toyota", "Innova", 4);
        // vehicles[1] = new Bike(102, "Honda", "Activa", 125);
        // vehicles[2] = new Bus(103, "Volvo", "B11R", 50);
        // foreach(Vehicle v in vehicles)
        // {
        //     v.Start();
        // }






        // SHAPE CALCULATOR
    //     Shape[] shapes = new Shape[3];
    //     shapes[0] = new Rectangle(10, 5);
    //     shapes[1] = new Circle(7);
    //     shapes[2] = new Square(4);
    //     foreach (Shape s in shapes)
    // {
    //     Console.WriteLine("Area: " + s.CalculateArea());
    //     Console.WriteLine("Perimeter: " + s.CalculatePerimeter());
    //     Console.WriteLine();
    // }







IFileStorage local = new LocalFileStorage();
IFileStorage azure = new AzureFileStorage();
IFileStorage aws = new AwsFileStorage();

FileManager manager = new FileManager();

// Upload single file
manager.Upload(local, "report.pdf");
manager.Upload(azure, "employee.txt");
manager.Upload(aws, "image.png");

// Upload multiple files
string[] files = {"file1.pdf", "file2.txt", "file3.png"};

manager.Upload(azure, files);

// Delete files
local.Delete("report.pdf");
azure.Delete("employee.txt");
aws.Delete("image.png");





    }
}
