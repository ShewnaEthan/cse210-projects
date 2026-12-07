using System.Reflection.Emit;

public class SwimmingActivity : Activity
{
    private double _laps;

    public SwimmingActivity(string name, string date, double length, double laps) : base(name, date, length)
    {
        _name = name;
        _date = date;
        _length = length;
        _laps = laps;
    }
    public override double GetDistance()
    {
        return _laps * 50 / 1000;
    }
    public override double GetSpeed()
    {
        return GetDistance() / _length * 60;
    }

    public override double GetPace()
    {
        return 60 / GetDistance();
    }

}