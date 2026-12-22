namespace ConsoleDemo;

public class Rectangle
{
    public int Length { get; set; }
    public int Width { get; set; }

    public int CalculateArea()
    {
        return Length*Width;
    }

    public int CalculatePerimeter()
    {
        return 2*(Length+Width);
    }



}
