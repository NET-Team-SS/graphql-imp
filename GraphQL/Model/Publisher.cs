namespace GraphQL.Model
{
    public class Publisher
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
