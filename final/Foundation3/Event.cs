public class Event
{
    private string _title;
    private string _description;
    private string _date;
    private string _time;
    private string _eventType;
    private Address _address;

    public Event(string title, string description, string date,
        string time, string eventType, Address address)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _eventType = eventType;
        _address = address;
    }

    public string GetDetails()
    {
        return $"{_title}\n{_description}\n{_date}\n{_time}\n{_address.GetAddress()}";
    }

    public virtual string GetFullDetails()
    {
        return $"{GetDetails()}\nEvent Type: {_eventType}";
    }

    public string GetShortDescription()
    {
        return $"{_eventType}: {_title}, {_date}";
    }
}