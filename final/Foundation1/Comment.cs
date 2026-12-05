public class Comment
{
    private string _user;
    private string _content;
    public Comment(string user, string content)
    {
        _user = user;
        _content = content;
    }
    public string GetUser()
    {
        return _user;
    }
    public string GetContent()
    {
        return _content;
    }
    public void DisplayComment()
    {
        Console.WriteLine($"\t{_user}: {_content}");
    }
}