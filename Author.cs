namespace ADO_.NET_Lesson_3;

public partial class Author
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;
    public override string ToString()
    {
        return $"Author :{FirstName} {LastName}";
    }

}
