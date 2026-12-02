public class MyRectangle : Shape
{
    private double _length;
    private double _width;
    public MyRectangle(string color, double length, double width)
    {
        SetColor(color);
        _length = length;
        _width = width;
    }

    public override double GetArea()
    {
        return _length * _width;
    }
}