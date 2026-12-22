namespace Practice;

public class OpenClose//Open for extension, closed for modification
{
    public void Generate(string reportType)
    {
        if (reportType == "PDF")
        {
            Console.WriteLine("Generating PDF report");
        }
        else if (reportType == "Excel")
        {
            Console.WriteLine("Generating Excel report");
        }
        else if (reportType == "CSV")
        {
            Console.WriteLine("Generating CSV report");
        }
    }
}
