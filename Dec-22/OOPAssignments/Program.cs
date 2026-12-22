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
        Inventory i1=new Inventory();
        i1.ItemId=101;
        i1.ItemName="Laptop";
        i1.AddStock(20);
        i1.RemoveStock(30);
        i1.DisplayStock();
        i1.AddStock(-10);
        i1.RemoveStock(10000);
        


    }
}
