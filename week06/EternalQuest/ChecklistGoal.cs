public class ChecklistGoal : Goal
{
    private int _amountComplete;
    private int _target;
    private int _bonus;
    public ChecklistGoal(string name, string description, int points, int target, int bonus) : base(name, description, points)
    {
        SetShortName(name);
        SetDescription(description);
        SetPoints(points);
        _target = target;
        _bonus = bonus;
    }
    public override int RecordEvent()
    {
        _amountComplete++;
        int pointAmount = GetPoints();
        if (_amountComplete >= _target)
        {
            pointAmount = _bonus;
        }
        return pointAmount;
    }
    public override bool IsComplete()
    {
        bool isComplete = false;
        if (_amountComplete >= _target)
        {
            isComplete = true;
        }
        return isComplete;
    }
    public override string GetDetailsString()
    {
        return $"{GetShortName()} ({GetDescription()}) -- Currently Completed: {_amountComplete}/{_target}";
    }
    public override string GetRepresentationString()
    {
        return $"ChecklistGoal~{GetShortName()}~{GetDescription()}~{GetPoints()}~{_bonus}~{_target}~{_amountComplete}";
    }
}