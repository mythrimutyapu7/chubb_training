namespace WebApiDemo.Models;

public class Student
{
    public int ID { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    public int? CourseId { get; set; }

    public virtual Course? Course { get; set; }
}