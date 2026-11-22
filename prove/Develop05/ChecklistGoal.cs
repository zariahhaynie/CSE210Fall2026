using System;
class ChecklistGoal : BaseGoal
{
    private int _target;
    private int _amountCompleted;
    private int _bonus;

    public ChecklistGoal() : base("ChecklistGoal")
    {
        Console.Write("How many times must this goal be completed? ");
        _target = int.Parse(Console.ReadLine());

        Console.Write("What is the bonus for completing the goal? ");
        _bonus = int.Parse(Console.ReadLine());

        _amountCompleted = 0;
    }

    public ChecklistGoal(string name, string description, int points,
        bool status, int target, int amountCompleted, int bonus)
        : base(name, description, points, status, "ChecklistGoal")
    {
        _target = target;
        _amountCompleted = amountCompleted;
        _bonus = bonus;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            return 0;
        }

        _amountCompleted++;

        int earnedPoints = GetPoints();

        if (_amountCompleted >= _target)
        {
            earnedPoints += _bonus;
            SetComplete(true);
        }

        return earnedPoints;
    }

    public override string GetConsoleString()
    {
        return base.GetConsoleString() +
            $" -- Completed {_amountCompleted}/{_target} times";
    }

    public override string GetSaveString()
    {
        return base.GetSaveString() +
            $"|{_target}|{_amountCompleted}|{_bonus}";
    }
}
