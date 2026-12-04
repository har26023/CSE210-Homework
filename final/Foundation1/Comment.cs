class Comment
{
    private string _commenter;
    private string _comment;

    public Comment(string commenter, string comment)
    {
        _commenter = commenter;
        _comment = comment;
    }

    public string PrintComment()
    {
        return $"{_commenter}\n{_comment}";
    }
}