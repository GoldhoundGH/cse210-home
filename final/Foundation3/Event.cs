public abstract class Event
{
    private string _title;
    private string _type;
    private string _desc;
    private string _date;
    private string _time;
    private Address _address; 

    public Event(string title, string desc, string date, string time, Address address)
    {
        _title = title;
        _desc = desc;
        _date = date;
        _time = time;
        _address = address;
    }
    public void SetType(string type)
    {
        _type = type;
    }
    public void BasicDisplay()
    {
        Console.WriteLine($"\n\nEvent: {_title}");
        Console.WriteLine($"\n{_desc}");
        Console.WriteLine($"\nHeld on {_date} at {_time} at:");
        Console.WriteLine(_address.GetAddress());
        Console.WriteLine("________________________________________");
        Console.WriteLine();
    }
    public void ShortDisplay()
    {
        Console.WriteLine($"\n\n{_type}: {_title} - {_date}\n");
    }
    public void FullDisplay()
    {
        Console.WriteLine($"\n\n{_type}: {_title}");
        Console.WriteLine(SpecificsDisplay());
        Console.WriteLine($"\n{_desc}");
        Console.WriteLine($"\nHeld on {_date} at {_time} at:");
        Console.WriteLine(_address.GetAddress());
        Console.WriteLine("________________________________________");
        Console.WriteLine();
    }
    public abstract string SpecificsDisplay();
}