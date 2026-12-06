public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string name, string description, int points) : base(name, description, points)
    {
        SetShortName(name);
        SetDescription(description);
        SetPoints(points);
        _isComplete = false;
    }
    public override int RecordEvent()
    {
        _isComplete = true;
        return GetPoints();
    }
    public override bool IsComplete()
    {
        return _isComplete;
    }
    public override string GetRepresentationString()
    {
        return $"SimpleGoal~{GetShortName()}~{GetDescription()}~{GetPoints()}~{_isComplete}";
    }
}