public class Reception : Event
{
    private string _email;

    public Reception(string title, string desc, string date, string time, Address address, string email) : base (title, desc, date, time, address)
    {
        SetType("Reception");
        _email = email;
    }

    public override string SpecificsDisplay()
    {
        return $"RSVP: {_email}";
    }
}