class Video
{
    private string _title;
    private string _author;
    private int _length;
    private List<string> _names = new List<string>();
    private List<string> _comments = new List<string>();

    public void DisplayVideo()
    {
        Console.WriteLine($"Video: {_title} - By {_author}, {_length} seconds long");
    }
    public void DisplayComments()
    {
        int count = _names.Count;
        Console.WriteLine("Comments:");
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"{_names[i]} - {_comments[i]}");
        }
    }
    public void MakeComment(string name, string text)
    {
        Comment comment = new Comment();
        comment.SetName(name);
        comment.SetComment(text);
        _names.Add(comment.GetName());
        _comments.Add(comment.GetComment());
    }
    public void SetTitle(string title)
    {
        _title = title;
    }
    public void SetAuthor(string author)
    {
        _author = author;
    }
    public void SetLength(int length)
    {
        _length = length;
    }
}