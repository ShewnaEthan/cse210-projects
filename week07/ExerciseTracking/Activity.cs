using System.Diagnostics;

public abstract class activity
{
    protected string _name;
    protected string _date;
    protected double _length;

    public Activity(string name, string date, double length) 
    {
        _name = name;
        _date = date;
        _length = length;
    }

    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();
    public virtual string GetSummary()
    {
        return $"{_date} {_name} ({_length} min) - Distance: {GetDistance()} km, Speed: {GetSpeed()} kph, Pace: {GetPace()} min per km";
    }
}