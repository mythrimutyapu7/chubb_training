namespace Practice;

public class ReportService
{
    public void Generate(IReport report)
    {
        report.Generate();
    }
}
