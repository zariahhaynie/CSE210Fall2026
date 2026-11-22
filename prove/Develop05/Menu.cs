
using System;
using System.Collections.Generic;
using System.IO;

class Menu
{
    private List<BaseGoal> _goals = new List<BaseGoal>();
    private int _score = 0;

    public void Run()
    {
        int choice = 0;

        while (choice != 6)
        {
            Console.WriteLine();
            Console.WriteLine($"You have {_score} points.");
            Console.WriteLine("1. Create Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");
            Console.Write("Choose an option: ");

            choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                CreateGoal();
            }
            else if (choice == 2)
            {
                ListGoals();
            }
            else if (choice == 3)
            {
                SaveGoals();
            }
            else if (choice == 4)
            {
                LoadGoals();
            }
            else if (choice == 5)
            {
                RecordEvent();
            }
        }
    }

    private void CreateGoal()
    {
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.Write("Choose a goal type: ");

        int choice = int.Parse(Console.ReadLine());

        if (choice == 1)
        {
            _goals.Add(new SimpleGoal());
        }
        else if (choice == 2)
        {
            _goals.Add(new EternalGoal());
        }
        else if (choice == 3)
        {
            _goals.Add(new ChecklistGoal());
        }
    }

    private void ListGoals()
    {
        Console.WriteLine("Your goals:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetConsoleString()}");
        }
    }

    private void RecordEvent()
    {
        ListGoals();

        Console.Write("Which goal did you accomplish? ");
        int choice = int.Parse(Console.ReadLine());

        int points = _goals[choice - 1].RecordEvent();
        _score += points;

        Console.WriteLine($"You earned {points} points!");
    }

    private void SaveGoals()
    {
        Console.Write("Filename: ");
        string filename = Console.ReadLine();

        using (StreamWriter file = new StreamWriter(filename))
        {
            file.WriteLine(_score);

            foreach (BaseGoal goal in _goals)
            {
                file.WriteLine(goal.GetSaveString());
            }
        }
        Console.WriteLine("Saved goal");
    }

    private void LoadGoals()
    {
        Console.Write("Filename: ");
        string filename = Console.ReadLine();

        string[] lines = File.ReadAllLines(filename);

        _score = int.Parse(lines[0]);
        _goals.Clear();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');

            string type = parts[0];
            string name = parts[1];
            string description = parts[2];
            int points = int.Parse(parts[3]);
            bool complete = bool.Parse(parts[4]);

            if (type == "SimpleGoal")
            {
                _goals.Add(new SimpleGoal(name, description, points, complete));
            }
            else if (type == "EternalGoal")
            {
                _goals.Add(new EternalGoal(name, description, points, complete));
            }
            else if (type == "ChecklistGoal")
            {
                int target = int.Parse(parts[5]);
                int amount = int.Parse(parts[6]);
                int bonus = int.Parse(parts[7]);

                _goals.Add(new ChecklistGoal(name, description, points,
                    complete, target, amount, bonus));
            }
        }
    }
}
