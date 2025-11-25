namespace GraphQL.Model
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public int AuthorId { get; set; }
        public Author Author { get; set; } = default!;
        public int PublisherId { get; set; }
        public Publisher Publisher { get; set; } = default!;
    }
}
