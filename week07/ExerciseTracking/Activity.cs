public abstract class Activity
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
    public string GetSummary()
    {
        return $"{_date} {_name} ({_length} min) - Distance: {Math.Round(GetDistance(), 1)} km, Speed: {Math.Round(GetSpeed(), 1)} kph, Pace: {Math.Round(GetPace(), 1)} min per km";
    }
}