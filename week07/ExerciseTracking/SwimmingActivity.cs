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
        
    }
    public override double GetSpeed()
    {

    }

    public override double GetPace()
    {

    }

}