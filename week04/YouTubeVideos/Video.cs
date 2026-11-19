public class Video
{
    private string _author;
    private string _title;
    private int _length;
    private List<Comment> _comments;
    public Video(string author, string title, int length)
    {
        _author = author;
        _title = title;
        _length = length;
        _comments = [];
    }
    public void DisplayVideo()
    {
        Console.WriteLine($"'{_title}' by {_author}");
        Console.WriteLine($"The video is {_length} seconds long.");
        Console.WriteLine();
        Console.WriteLine($"This video has {GetNumberOfComments()} comments:");
        foreach (Comment comment in _comments)
        {
            comment.DiplayComment();
        }
    }
    public void AddComment(string author, string text)
    {
        _comments.Add(new Comment(author, text));
    }
    public int GetNumberOfComments()
    {
        return _comments.Count();
    }
}