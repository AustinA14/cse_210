class ChecklistGoal : Goal
{
    private int _target;
    private int _bonusPoints;
    private int _amountDone;

    public ChecklistGoal(string name, string desc, int points, int target, int bonusPoints, int amountDone) : base(name, desc, points)
    {
        _target = target;
        _bonusPoints = bonusPoints;
        _amountDone = amountDone;
    }

    public override string ToFileString()
    {
        return $"ChecklistGoal|{_name}|{_desc}|{_points}|{_target}|{_bonusPoints}|{_amountDone}";
    }

    public override string IsComplete()
    {
        if(_amountDone >= _target)
        {
            return "X";
        }
        else
        {
            return " ";
        }
    }
    
    public override int RecordEvent()
    {
        _amountDone++;
        if(_amountDone >= _target)
        {
            return _bonusPoints + _points;
        }
        else
        {
            return _points;
        }
    }

    public override void DisplayGoal(int number)
    {
        Console.WriteLine($"{number}. [{IsComplete()}] {_name} ({_desc}) -- Currently completed: {_amountDone}/{_target}");
    }
}