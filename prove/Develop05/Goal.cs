abstract class Goal 
{
    protected string _name;
    protected string _desc;
    protected int _points;
    protected bool _complete = false;

    public string GetName()
    {
        return _name;
    }
    public Goal(string name, string desc, int points)
    {
        _name = name;
        _desc = desc;
        _points = points;
    }
    public virtual void DisplayGoal(int number)
    {
        Console.WriteLine($"{number}. [{IsComplete()}] {_name} ({_desc})");
    }
    public virtual int RecordEvent()
    {
        return _points;
    }
    public virtual string IsComplete()
    {
        return _complete ? "X" : " ";
    }
    public abstract string ToFileString();
}
