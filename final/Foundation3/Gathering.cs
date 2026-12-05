public class Gathering : Event
{
    private string _weather;
    public Gathering(string title, string desc, string date, string time, Address address, string weather) : base (title, desc, date, time, address)
    {
        SetType("Outdoor Gathering");
        _weather = weather;
    }

    public override string SpecificsDisplay()
    {
        return $"Weather Forecast: {_weather}";
    }
}