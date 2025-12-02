//Converting the given properties and methods ino expression-boiled members

public class Rectangle
{
    private double length;
    private double breadth;

    public double Length
    {
        get => length;
        set => length = value;

    }

    public double Breadth
    {
        get => breadth;
        set => breadth = value;
    }

    public double GetArea() => length * breadth;   // Edxpression-bodied method

    public double GetPerimeter() => 2 * (length + breadth);    //New expression-bodied method

    public string ShowDetails() => $"Length: {length}, Breadth: {breadth}";  //Expression-bodied method
}