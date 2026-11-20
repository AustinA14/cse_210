class SimpleGoal : Goal 
{

    public SimpleGoal(string name, string desc, int points, bool complete) : base(name, desc, points)
    {
        _complete = complete;
    }

    public override string ToFileString()
    {
        return $"SimpleGoal|{_name}|{_desc}|{_points}|{_complete}";
    }

    public override int RecordEvent()
    {
        _complete = true;
        return _points;
    }
}
