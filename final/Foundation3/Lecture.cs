public class Lecture : Event
{
    private string _speaker;
    private int _capacity;

    public Lecture(string title, string desc, string date, string time, Address address, string speaker, int capacity) : base (title, desc, date, time, address)
    {
        SetType("Lecture");
        _speaker = speaker;
        _capacity = capacity;
    }
    public string GetSpeaker()
    {
        return _speaker;
    }
    public int GetCapacity()
    {
        return _capacity;
    }
    public override string SpecificsDisplay()
    {
        return $"Speaker: {GetSpeaker()}\nSeating Capacity: {GetCapacity()}";
    }
}