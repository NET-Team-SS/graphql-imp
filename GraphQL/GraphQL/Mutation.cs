using GraphQL.Data;
using GraphQL.Model;

namespace GraphQL.GraphQL
{
    public class Mutation
    {
        public async Task<Author> AddAuthor([Service] AppDbContext context, string name)
        {
            var author = new Author { Name = name };
            context.Authors.Add(author);
            await context.SaveChangesAsync();
            return author;
        }

        public async Task<Book> AddBook([Service] AppDbContext context, string title, int authorId, int publisherId)
        {
            var book = new Book { Title = title, AuthorId = authorId, PublisherId = publisherId };
            context.Books.Add(book);
            await context.SaveChangesAsync();
            return book;
        }

        public async Task<Publisher> AddPublisher([Service] AppDbContext context, string name)
        {
            var publisher = new Publisher { Name = name };
            context.Publishers.Add(publisher);
            await context.SaveChangesAsync();
            return publisher;
        }

        public async Task<bool> DeleteAuthor([Service] AppDbContext context, int id)
        {
            var author = await context.Authors.FindAsync(id);
            if (author == null) return false;
            context.Authors.Remove(author);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteBook([Service] AppDbContext context, int id)
        {
            var book = await context.Books.FindAsync(id);
            if (book == null) return false;
            context.Books.Remove(book);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePublisher([Service] AppDbContext context, int id)
        {
            var publisher = await context.Publishers.FindAsync(id);
            if (publisher == null) return false;
            context.Publishers.Remove(publisher);
            await context.SaveChangesAsync();
            return true;
        }
    }
}