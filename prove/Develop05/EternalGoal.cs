class EternalGoal : BaseGoal
{
    public EternalGoal() : base("EternalGoal")
    {
    }

    public EternalGoal(string name, string description, int points, bool status)
        : base(name, description, points, status, "EternalGoal")
    {
    }

    public override int RecordEvent()
    {
        return GetPoints();
    }
}
