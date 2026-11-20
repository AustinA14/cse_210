class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int points = 0;

    public void Start()
    {
        do
        {
            // menu
            Console.WriteLine($"You have {points} points");
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine(" 1. Create New Goal");
            Console.WriteLine(" 2. List Goals");
            Console.WriteLine(" 3. Save Goals");
            Console.WriteLine(" 4. Load Goals");
            Console.WriteLine(" 5. Record Event");
            Console.WriteLine(" 6. Quit");
            Console.Write("Select a choice from the menu: ");
            string answer = Console.ReadLine();

            switch (answer)
            {
                case "1":
                {
                    Console.WriteLine();
                    CreateGoal();
                    break;
                }
                case "2":
                {
                    Console.WriteLine();
                    ListGoals();
                    break;
                }
                case "3":
                {
                    Console.Write("Please enter the name of the file: ");
                    string filename = Console.ReadLine();
                    SaveToFile(filename);
                    break;
                }
                case "4":
                {
                    Console.Write("Please enter the name of the file: ");
                    string filename = Console.ReadLine();
                    LoadFromFile(filename);
                    break;
                }
                case "5":
                {
                    Console.WriteLine();
                    RecordGoalEvent();
                    break;
                }
                case "6":
                {
                    return;
                }
                default:
                    Console.WriteLine("Please enter a valid option.");
                    break;
            }
        } while(true);
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine(" 1. Simple Goal");
        Console.WriteLine(" 2. Eternal Goal");
        Console.WriteLine(" 3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");
        string goalType = Console.ReadLine();

        Console.Write("What is the name of your goal? ");
        string goalName = Console.ReadLine();
        Console.Write("What is a short description of it? ");
        string goalDesc = Console.ReadLine();
        Console.Write("What is the amount of points associated with this goal? ");
        string goalPointsString = Console.ReadLine();
        int goalPoints = int.Parse(goalPointsString);

        if (goalType == "1")
        {
            _goals.Add(new SimpleGoal(goalName, goalDesc, goalPoints, false));
        }
        else if (goalType == "2")
        {
            _goals.Add(new EternalGoal(goalName, goalDesc, goalPoints));
        }
        else if (goalType == "3")
        {
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            string goalTotal = Console.ReadLine();
            int goalTotalInt = int.Parse(goalTotal);
            Console.Write("What is the bonus for accomplishing it that many times? ");
            string goalBonus = Console.ReadLine();
            int goalBonusInt = int.Parse(goalBonus);

            _goals.Add(new ChecklistGoal(goalName, goalDesc, goalPoints, goalTotalInt, goalBonusInt, 0));
        }
        else
        {
            return;
        }

    }
    public void ListGoals()
    {
        Console.WriteLine("The goals are:");
        int number = 1;
        
        foreach(Goal goal in _goals)
        {
            goal.DisplayGoal(number);
            number++;
        }
    }

    public void RecordGoalEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        int number = 1;
        foreach(Goal goal in _goals)
        {
            Console.WriteLine($"{number}. {goal.GetName()}");
            number++;
        }
        Console.Write("Which goal did you accomplish? ");
        string goalDone = Console.ReadLine();
        int index = int.Parse(goalDone) - 1;
        int pointsEarned = _goals[index].RecordEvent();
        Console.WriteLine($"Congratulations! You have earned {pointsEarned} points!");
        points += pointsEarned;
    }

    public void SaveToFile(string filename)
    {
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.ToFileString());
            }
        }
    }
    public void LoadFromFile(string filename)
    {
        _goals.Clear();
        string[] lines = File.ReadAllLines(filename);

        foreach (string line in lines)
        {
            string[] parts = line.Split("|");
            string type = parts[0];
            
            if (type == "SimpleGoal")
            {
                _goals.Add(new SimpleGoal(parts[1], parts[2], int.Parse(parts[3]), bool.Parse(parts[4])));
            }
            else if (type == "EternalGoal")
            {
                _goals.Add(new EternalGoal(parts[1], parts[2], int.Parse(parts[3])));
            }
            else if (type == "ChecklistGoal")
            {
                _goals.Add(new ChecklistGoal(parts[1], parts[2], int.Parse(parts[3]), int.Parse(parts[4]), int.Parse(parts[5]), int.Parse(parts[6])));
            }
        }
    }
}