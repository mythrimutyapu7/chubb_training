namespace CSharpPractice;

public class Calci
{
    public int Add(int a,int b)
    {
        return a+b;
    }
    public int Add(int a,int b,int c)
    {
        return a+b+c;
    }
    public int Add(int a,int b,int c,int d)
    {
        return a+b+c+d;
    }

    public int Sub(int a,int b)
    {
        return a-b;
    }
    public int Sub(int a,int b,int c)
    {
        return a-b-c;
    }

    public int mul(int a,int b)
    {
        return a*b;
    }
    public int mul(int a,int b,int c){
        return a*b*c;
    }
    public double div(int a,int b)
    {
        return (double)a/b;
    }
    public double div(int a)
    {
        return (double) a/2;
    }
}
