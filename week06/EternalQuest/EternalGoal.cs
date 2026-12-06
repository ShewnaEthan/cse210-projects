public class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points) : base(name, description, points)
    {
        SetShortName(name);
        SetDescription(description);
        SetPoints(points);
    }
    public override int RecordEvent()
    {
        return GetPoints();
    }
    public override bool IsComplete()
    {
        return false;
    }
    public override string GetRepresentationString()
    {
        return $"EternalGoal~{GetShortName()}~{GetDescription()}~{GetPoints()}";
    }
}