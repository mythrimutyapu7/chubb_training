namespace AdvancedAssignment;

class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public int CourseId { get; set; }

    public Student(int studentId, string name, int courseId)
    {
        StudentId = studentId;
        Name = name;
        CourseId = courseId;
    }
}