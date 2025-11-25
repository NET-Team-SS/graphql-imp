using GraphQL.Data;
using GraphQL.Model;
using Microsoft.EntityFrameworkCore;

namespace GraphQL.GraphQL.Resolvers
{
    public class AuthorResolvers
    {
        public async Task<List<Book>> GetBooks([Parent] Author author, [Service] AppDbContext context)
        {
            return await context.Books.Where(b => b.AuthorId == author.Id).Include(b => b.Publisher).ToListAsync();
        }
    }

    public class BookResolvers
    {
        public async Task<Publisher> GetPublisher([Parent] Book book, [Service] AppDbContext context)
        {
            return await context.Publishers.FirstOrDefaultAsync(p => p.Id == book.PublisherId) ?? new Publisher { Id = 0, Name = "Unknown" };
        }
    }
}
