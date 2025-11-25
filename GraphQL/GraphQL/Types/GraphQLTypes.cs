namespace GraphQL.GraphQL.Types
{
    public class AuthorType
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public List<BookType> Books { get; set; } = new();
    }

    public class BookType
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public PublisherType Publisher { get; set; } = new();
    }

    public class PublisherType
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
    }
}
