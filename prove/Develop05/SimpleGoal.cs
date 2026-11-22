using System; //lookup
using System.Threading;
class SimpleGoal : BaseGoal
{
    public SimpleGoal() : base("SimpleGoal")
    {
    }

    public SimpleGoal(string name, string description, int points, bool status)
        : base(name, description, points, status, "SimpleGoal")
    {
    }

    
public override int RecordEvent()
{
    //creativityZ???
    if (IsComplete())
    {
        return 0;
    }

    Console.Write("Completing goal ");

    string[] spinner = { "|", "/", "-", "\\" };

    for (int i = 0; i < 12; i++)
    {
        Console.Write(spinner[i % 4]);
        Thread.Sleep(200);
        Console.Write("\b");
    }

    Console.WriteLine();
    Console.WriteLine("Congratulations! Goal completed!");

    return MarkComplete();
}

}
