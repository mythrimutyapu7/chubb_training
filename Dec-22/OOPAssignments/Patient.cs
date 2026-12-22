namespace OOPAssignments;

public class Patient
{
 public int PatientId { get; set; }
 public string Name { get; set; }
 public int NumberOfDays { get; set; }
 public int ChargePerDay { get; set; }

 private int age;

public int Age {
        get
        {
            return age;
        }
        set
        {
            if(value>=0 && value <= 120)
            {
                age=value;
            }
            else
            {
                Console.WriteLine("Invalid Age");
            }
        }
}



    public Patient()
    {
        
    }
 public  Patient(int patientId, string name, int age, int nofDays, int chargePerDay)
    {
        PatientId=patientId;
        Name=name;
        Age=age;
        NumberOfDays=nofDays;
        ChargePerDay=chargePerDay;
    }
    


 public int CalculateBill()
    {
        return NumberOfDays*ChargePerDay;
    }
    public void DisplayDetails()
{
    Console.WriteLine($"Patient ID: {PatientId}");
    Console.WriteLine($"Name: {Name}");
    Console.WriteLine($"Age: {Age}");
    Console.WriteLine($"Number of Days: {NumberOfDays}");
    Console.WriteLine($"Charge Per Day: {ChargePerDay}");
    Console.WriteLine($"Total Bill: {CalculateBill()}");
    
}
}
