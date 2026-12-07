public class RunningActivity : Activity
{
    private double _distance;

    public RunningActivity(string name, string date, double length, double distance) : base(name, date, length)
    {
        _name = name;
        _date = date;
        _length = length;
        _distance = distance;
    }

    public override double GetDistance()
    {
        return _distance;
    }

    public override double GetSpeed()
    {
        return _distance / _length * 60;
    }

    public override double GetPace()
    {
        return _length / _distance;
    }
}