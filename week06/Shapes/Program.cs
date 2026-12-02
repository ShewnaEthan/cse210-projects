using System;
using System.Drawing;
using System.Runtime.CompilerServices;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes = [];
        Square square = new Square("Red", 4);
        shapes.Add(square);
        MyRectangle rectangle = new MyRectangle("Purple", 3, 5);
        shapes.Add(rectangle);
        Circle circle = new Circle("Yellow", 4);
        shapes.Add(circle);
        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"Color: {shape.GetColor()} Area: {shape.GetArea()}");
        }

    }
}