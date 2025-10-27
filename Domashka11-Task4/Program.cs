using System;

class Rectangle
{
    private double width;
    private double height;

    public double Width
    {
        get { return width; }
        set
        {
            if (value > 0)
                width = value;
            else
                Console.WriteLine("Ширина должна быть больше 0!");
        }
    }

    public double Height
    {
        get { return height; }
        set
        {
            if (value > 0)
                height = value;
            else
                Console.WriteLine("Высота должна быть больше 0!");
        }
    }

    public Rectangle(double width, double height)
    {
        this.Width = width;
        this.Height = height;
    }

    public void Area()
    {
        double area = width * height;
        Console.WriteLine($"Площадь прямоугольника: {area}.");
    }
}

class Program
{
    static void Main()
    {
        Rectangle rectangle = new Rectangle(10, 5);
        rectangle.Area();
        rectangle.Width = -5;
        rectangle.Area();

        Console.ReadLine();
    }
}