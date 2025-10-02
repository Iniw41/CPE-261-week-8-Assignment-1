//Francis Rainier C. Cutamora CPE 261

using System;

abstract class Shape
{
    protected float width;
    protected float height;

    public Shape(float width, float height)
    {
        this.width = width;
        this.height = height;
    }

    public abstract float CalculateSurface();
}

class Rectangle : Shape
{
    public Rectangle(float width, float height) : base(width, height) { }

    public override float CalculateSurface()
    {
        return width * height;
    }
}

class Triangle : Shape
{
    public Triangle(float width, float height) : base(width, height) { }

    public override float CalculateSurface()
    {
        return (width * height) / 2;
    }
}

class Circle : Shape
{
    public Circle(float radius) : base(radius, radius) { }

    public override float CalculateSurface()
    {
        return (float)(Math.PI * width * height);
    }
}

internal class Program
{
    private static void Main(string[] args)
    {
        Shape[] shapes = new Shape[3];

        Console.WriteLine("Enter dimensions for Rectangle:");
        float rectWidth = GetPositiveFloat("Width: ");
        float rectHeight = GetPositiveFloat("Height: ");
        shapes[0] = new Rectangle(rectWidth, rectHeight);

        Console.WriteLine("\nEnter dimensions for Triangle:");
        float triBase = GetPositiveFloat("Base: ");
        float triHeight = GetPositiveFloat("Height: ");
        shapes[1] = new Triangle(triBase, triHeight);

        Console.WriteLine("\nEnter radius for Circle:");
        float radius = GetPositiveFloat("Radius: ");
        shapes[2] = new Circle(radius);

        float[] areas = new float[shapes.Length];
        for (int i = 0; i < shapes.Length; i++)
        {
            areas[i] = shapes[i].CalculateSurface();
        }

        Console.WriteLine("\nCalculated Areas:");
        for (int i = 0; i < shapes.Length; i++)
        {
            Console.WriteLine($"{shapes[i].GetType().Name} area: {areas[i]}");
        }
    }

    private static float GetPositiveFloat(string message)
    {
        float value;
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine();

            if (float.TryParse(input, out value) && value >= 0)
            {
                return value;
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter a non-negative number.");
            }
        }
    }
}
