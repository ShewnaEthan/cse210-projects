using System.IO;
public class GoalManager
{
    private List<Goal> _goals;
    private int _score;
    public GoalManager()
    {
        _goals = [];
        _score = 0;
    }
    public void Start()
    {


        int menuChoice = 0;
        while (menuChoice != 6)
        {
            DisplayPlayerInfo();
            Console.WriteLine("\nMenu Options: ");
            Console.WriteLine(" 1. Create New Goal");
            Console.WriteLine(" 2. List Goals");
            Console.WriteLine(" 3. Record Event");
            Console.WriteLine(" 4. Load Goals");
            Console.WriteLine(" 5. Save Goals");
            Console.WriteLine(" 6. Quit");
            Console.Write("Select a choice from the menu: ");
            menuChoice = int.Parse(Console.ReadLine());
            if (menuChoice == 1)
            {
                CreateGoal();
            }
            if (menuChoice == 2)
            {
                ListGoalDetails();
            }
            if (menuChoice == 3)
            {
                RecordEvent();
            }
            if (menuChoice == 4)
            {
                LoadGoals();
            }
            if (menuChoice == 5)
            {
                SaveGoals();
            }
            if (menuChoice == 6)
            {
                break;
            }
        }
        Console.WriteLine("Exiting Program...");
    }
    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"\nYou have {_score} points");
    }
    public void ListGoalNames()
    {
        Console.WriteLine("Your Goals are:");
        int i = 1;
        foreach (Goal goal in _goals)
        {

            if (goal.IsComplete())
            {
                Console.WriteLine($" {i}. [X] {goal.GetShortName()}");
            }
            else
            {
                Console.WriteLine($" {i}. [ ] {goal.GetShortName()}");
            }
            i++;
        }
        
    }
    public void ListGoalDetails()
    {
        Console.WriteLine("Your Goals are:");
        int i = 1;
        foreach (Goal goal in _goals)
        {

            if (goal.IsComplete())
            {
                Console.WriteLine($" {i}. [X] {goal.GetDetailsString()}");
            }
            else
            {
                Console.WriteLine($" {i}. [ ] {goal.GetDetailsString()}");
            }
            i++;
        }
        
    }
    public void CreateGoal()
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine(" 1. Simple Goal");
        Console.WriteLine(" 2. Eternal Goal");
        Console.WriteLine(" 3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");
        int goalType = int.Parse(Console.ReadLine());
        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write("\nWhat is a short description of your goal? ");
        string description = Console.ReadLine();
        Console.Write("\nHow many points should this goal reward? ");
        int points = int.Parse(Console.ReadLine());
        if (goalType == 1)
        {
            SimpleGoal simpleGoal = new SimpleGoal(name, description, points);
            _goals.Add(simpleGoal);
        }
        else if (goalType == 2)
        {
            EternalGoal eternalGoal = new EternalGoal(name, description, points);
            _goals.Add(eternalGoal);
        }
        else if (goalType == 3)
        {
            Console.Write("How many times does this goal need to be acomplished for a bonus? ");
            int target = int.Parse(Console.ReadLine());
            Console.Write("What is the bonus of acomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine());

            ChecklistGoal checklistGoal = new ChecklistGoal(name, description, points, target, bonus);
            _goals.Add(checklistGoal);
        }
        else
        {
            Console.WriteLine("Invalid option try again");
        }
    }
    public void RecordEvent()
    {
        ListGoalNames();
        Console.Write("What goal did you acomplish? ");
        int goalToRecord = int.Parse(Console.ReadLine());
        if (!_goals[goalToRecord - 1].IsComplete())
        {
            int points = _goals[goalToRecord - 1].RecordEvent();
            Console.WriteLine($"Congrats you earned {points} points!");
            _score += points;
            Console.WriteLine($"You have {_score} points total");

        }
        else
        {
            Console.WriteLine("Goal already complete");
        }


    }
    public void SaveGoals()
    {
        Console.Write("What is the file name for the goal file? ");
        using (StreamWriter outputFile = new StreamWriter(Console.ReadLine()))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetRepresentationString());
            }
        }
    }
    public void LoadGoals()
    {
        _goals = [];
        Console.Write("What is the file name for the goal file? ");
        string[] lines = System.IO.File.ReadAllLines(Console.ReadLine());
        _score = int.Parse(lines[0]);
        foreach (string line in lines)
        {
            string[] parts = line.Split("~");
            if (parts[0] == "SimpleGoal")
            {
                Goal simpleGoal = new SimpleGoal(parts[1], parts[2], int.Parse(parts[3]));
                if (bool.Parse(parts[4]))
                {
                    simpleGoal.RecordEvent();
                }
                _goals.Add(simpleGoal);
            }
            else if (parts[0] == "EternalGoal")
            {
                Goal eternalGoal = new EternalGoal(parts[1], parts[2], int.Parse(parts[3]));
                _goals.Add(eternalGoal);
            }
            else if (parts[0] == "ChecklistGoal")
            {
                Goal checklistGoal = new ChecklistGoal(parts[1], parts[2], int.Parse(parts[3]), int.Parse(parts[5]), int.Parse(parts[4]));

                for (int i = 0; i < int.Parse(parts[6]); i++)
                {
                    checklistGoal.RecordEvent();
                }

                _goals.Add(checklistGoal);
            }
        }
    }
}