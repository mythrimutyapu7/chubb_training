namespace WebApiDemo.Models;

public class Course
{
    public int ID { get; set; }
    public string CourseName { get; set; } = string.Empty;

    public virtual ICollection<Student> Students { get; set; }
        = new List<Student>();
}