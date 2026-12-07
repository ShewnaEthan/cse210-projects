public class CyclingActivity : Activity
{
    private double _speed;

    public CyclingActivity(string name, string date, double length, double speed) : base(name, date, length)
    {
        _name = name;
        _date = date;
        _length = length;
        _speed = speed;
    }
    public override double GetDistance()
    {

    }

    public override double GetSpeed()
    {
        return _speed;
    }
    public override double GetPace()
    {

    }
}