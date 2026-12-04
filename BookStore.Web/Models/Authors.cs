namespace BookStore.Web.Models;

public class Author
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public static class AuthorStoreMemory
{
    public static readonly List<Author> Authors = new()
    {
        new() { Id = 1, Name = "Stanisław Lem" },
        new() { Id = 2, Name = "Bolesław Prus" }
    };
}