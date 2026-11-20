class EternalGoal : Goal
{
    public EternalGoal(string name, string desc, int points) : base(name, desc, points) {}

    public override string ToFileString()
    {
        return $"EternalGoal|{_name}|{_desc}|{_points}";
    }
}