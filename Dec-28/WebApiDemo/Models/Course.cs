namespace WebApiDemo.Models;

public class Course
{
    public int ID { get; set; }
    public string CourseName { get; set; } = string.Empty;

    public ICollection<Student> Students { get; set; }
        = new List<Student>();
}