using Practice;

class Program
{
    public static void Main(string[] args)
    {

        //compare reference
        // Employee e1=new Employee
        // {
        //     Id=101,
        //     Name="Mythri"
        // };
        // Employee e2=new Employee
        // {
        //     Id=101,
        //     Name="Mythri"
        // };
        // Console.WriteLine(e1==e2);




        //compare data -- use record
        // Employee e1=new Employee(101,"Mythri");
        // Employee e2=new Employee(101,"Mythri");
        // Console.WriteLine(e1==e2);


        //inheritance - IS A
        //composition - HAS A
        // Car c=new Car();
        // c.startCar();



        //open close principle
        ReportService report=new ReportService();
        report.Generate(new PDFReport());


    }
}
