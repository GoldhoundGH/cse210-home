public class Video
{
    private string _title;
    private string _author;
    private int _len;
    private List<Comment> _comments;
    public Video(string title, string author, int length)
    {
        _title = title;
        _author = author;
        _len = length;
        _comments = new List<Comment>();
    }
    public void AddComments(List<Comment> comments)
    {
        foreach (Comment comment in comments)
        {
            _comments.Add(comment);
        }
    }
    public void DisplayVideo()
    {
        Console.WriteLine($"{_title} by {_author} - Length: {_len} seconds - {_comments.Count()} comments:\n");
        DisplayComments();
    }

    private void DisplayComments()
    {
        foreach (Comment comment in _comments)
        {
            comment.DisplayComment();
        }
    }
}