public class Outdoor : Event
{
    private string _weather;

    public Outdoor(string title, string description, string date,
        string time, Address address, string weather)
        : base(title, description, date, time, "Outdoor", address)
    {
        _weather = weather;
    }

    public override string GetFullDetails()
    {
        return $"{base.GetFullDetails()}\nWeather: {_weather}";
    }
}