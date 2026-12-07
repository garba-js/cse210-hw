using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\nEternal Quest Program");
            Console.WriteLine("---------------------");

            DisplayPlayerInfo();

            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Record Goal Event");
            Console.WriteLine("4. Save Goals");
            Console.WriteLine("5. Load Goals");
            Console.WriteLine("6. Quit");

            Console.Write("Select an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;

                case "2":
                    ListGoalDetails();
                    break;

                case "3":
                    RecordEvent();
                    break;

                case "4":
                    SaveGoals();
                    break;

                case "5":
                    LoadGoals();
                    break;

                case "6":
                    running = false;
                    Console.WriteLine("Thank you for using Eternal Quest!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = (_score / 500) + 1;

        string levelTitle;

        if (level == 1)
        {
            levelTitle = "Beginner";
        }
        else if (level == 2)
        {
            levelTitle = "Goal Explorer";
        }
        else if (level == 3)
        {
            levelTitle = "Goal Achiever";
        }
        else if (level == 4)
        {
            levelTitle = "Goal Champion";
        }
        else
        {
            levelTitle = "Master Achiever";
        }

        Console.WriteLine($"Your Score: {_score}");
        Console.WriteLine($"Level: {level} - {levelTitle}");
        Console.WriteLine($"Progress to Next Level: {_score % 500}/500 points");
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine("\nYour Goals:");

        if (_goals.Count == 0)
        {
            Console.WriteLine("You have not created any goals yet.");
            return;
        }

        ListGoalNames();
    }

    public void CreateGoal()
    {
        Console.WriteLine("\nWhat type of goal would you like to create?");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Select a goal type: ");
        string type = Console.ReadLine();

        Console.Write("Enter the goal name: ");
        string name = Console.ReadLine();

        Console.Write("Enter the goal description: ");
        string description = Console.ReadLine();

        int points = ReadPositiveNumber("Enter the points for this goal: ");

        if (type == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
            Console.WriteLine("Simple goal created successfully.");
        }
        else if (type == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
            Console.WriteLine("Eternal goal created successfully.");
        }
        else if (type == "3")
        {
            int target = ReadPositiveNumber("How many times must you complete this goal? ");
            int bonus = ReadPositiveNumber("Enter the bonus points for completing it: ");

            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));

            Console.WriteLine("Checklist goal created successfully.");
        }
        else
        {
            Console.WriteLine("Invalid goal type.");
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals to record.");
            return;
        }

        Console.WriteLine("\nSelect a goal to record:");

        ListGoalNames();

        int choice = ReadPositiveNumber("Enter the goal number: ");

        if (choice < 1 || choice > _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        Goal selectedGoal = _goals[choice - 1];

        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("This goal is already complete.");
            return;
        }

        int earnedPoints = selectedGoal.RecordEvent();

        _score += earnedPoints;

        Console.WriteLine($"Congratulations! You earned {earnedPoints} points.");
        Console.WriteLine($"Your new score is {_score}.");
    }

    public void SaveGoals()
    {
        Console.Write("Enter the filename to save your goals: ");
        string filename = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Invalid filename.");
            return;
        }

        try
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                outputFile.WriteLine(_score);

                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(goal.GetStringRepresentation());
                }
            }

            Console.WriteLine("Goals saved successfully.");
        }
        catch (Exception)
        {
            Console.WriteLine("There was an error saving your goals.");
        }
    }

    public void LoadGoals()
    {
        Console.Write("Enter the filename to load your goals: ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);

            if (lines.Length == 0)
            {
                Console.WriteLine("The file is empty.");
                return;
            }

            int loadedScore = int.Parse(lines[0]);

            List<Goal> loadedGoals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');

                string type = parts[0];
                string name = Goal.Decode(parts[1]);
                string description = Goal.Decode(parts[2]);
                int points = int.Parse(parts[3]);

                if (type == "SimpleGoal")
                {
                    SimpleGoal goal = new SimpleGoal(name, description, points);
                    goal.SetComplete(bool.Parse(parts[4]));

                    loadedGoals.Add(goal);
                }
                else if (type == "EternalGoal")
                {
                    loadedGoals.Add(new EternalGoal(name, description, points));
                }
                else if (type == "ChecklistGoal")
                {
                    int target = int.Parse(parts[4]);
                    int bonus = int.Parse(parts[5]);
                    int completed = int.Parse(parts[6]);

                    ChecklistGoal goal = new ChecklistGoal(
                        name, description, points, target, bonus
                    );

                    goal.SetAmountCompleted(completed);

                    loadedGoals.Add(goal);
                }
            }

            _score = loadedScore;
            _goals = loadedGoals;

            Console.WriteLine("Goals loaded successfully.");
        }
        catch (Exception)
        {
            Console.WriteLine("There was an error loading the file. Check that the file is valid.");
        }
    }

    private int ReadPositiveNumber(string message)
    {
        int number;

        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out number) && number > 0)
            {
                return number;
            }

            Console.WriteLine("Please enter a number greater than zero.");
        }
    }
}