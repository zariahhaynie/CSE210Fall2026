using System;
abstract class BaseGoal
{
    private string _name;
    private string _description;
    private int _points;
    private bool _complete;
    private string _goaltype;

    public BaseGoal(string name, string description, int points, bool status, string goaltype)
    {

        _name = name;
        _description = description;
        _points = points;
        _complete = status;
        _goaltype = goaltype;
    }

    public BaseGoal(string goaltype)
    {
        SetGoalName();
        SetGoalDescription();
        SetGoalPoints();
        _complete = false;
        _goaltype = goaltype;
    }

    private void SetGoalName()
    {
        Console.Write("Enter the name of your goal: ");
        _name = Console.ReadLine();
    }

    private void SetGoalDescription()
    {
        Console.Write("Enter the description of your goal: ");
        _description = Console.ReadLine();
    }

    private void SetGoalPoints()
    {
        //todo
        Console.Write("Enter the number of points for your goal: ");
        _points = int.Parse(Console.ReadLine());
    }

    public virtual string GetConsoleString()
    {
        //todo
        string completeString = _complete ? "X" : " ";
        return $"[{completeString}] {_name} ({_description})";
    }

    public abstract int RecordEvent();

    public virtual string GetSaveString()
    {
        return $"{_goaltype}|{_name}|{_description}|{_points}|{_complete}";
    }

    public int MarkComplete()
    {
        _complete = true;
        return _points;
    }

    public bool IsComplete()
    {
        return _complete;
    }

    public int GetPoints()
    {
        return _points;
    }

    public void SetComplete(bool complete)
    {
        _complete = complete;
    }
}
