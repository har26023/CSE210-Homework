using System.Transactions;

class Video
{
    private string _title;
    private string _author;
    private string _length;
    private List<Comment> _comments;

    public Video(string title, string author, string length, List<Comment> comments)
    {
        _title = title;
        _author = author;
        _length = length;
        _comments = comments;
    }

    public int NumComments()
    {
        return _comments.Count;
    }

    public void Print()
    {
        Console.WriteLine($"Title: {_title}\nAuthor: {_author}\nLength: {_length}\nNumber of Comments: {NumComments()}\nComments:");
        foreach(Comment comment in _comments)
        {
            Console.WriteLine(comment.PrintComment());
        }
    }
}