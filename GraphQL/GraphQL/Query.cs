using GraphQL.Data;
using GraphQL.Model;
using Microsoft.EntityFrameworkCore;

namespace GraphQL.GraphQL
{
    public class Query
    {
        public async Task<Author?> GetAuthorById([Service] AppDbContext context, int id)
        {
            return await context.Authors
                .Include(a => a.Books)
                .ThenInclude(b => b.Publisher)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Book?> GetBookById([Service] AppDbContext context, int id)
        {
            return await context.Books
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<Publisher?> GetPublisherById([Service] AppDbContext context, int id)
        {
            return await context.Publishers
                .Include(p => p.Books)
                .ThenInclude(a => a.Author)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Book>> FilterBooks(
            [Service] AppDbContext context,
            string? bookName = null,
            string? publisherName = null,
            string? authorName = null)
        {
            var query = context.Books
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .AsQueryable();

            if (!string.IsNullOrEmpty(bookName))
                query = query.Where(b => b.Title.Contains(bookName));
            if (!string.IsNullOrEmpty(publisherName))
                query = query.Where(b => b.Publisher.Name.Contains(publisherName));
            if (!string.IsNullOrEmpty(authorName))
                query = query.Where(b => b.Author.Name.Contains(authorName));

            return await query.ToListAsync();
        }

        public async Task<List<Author>> GetAuthors([Service] AppDbContext context)
        {
            return await context.Authors
                .Include(a => a.Books)
                .ThenInclude(b => b.Publisher)
                .ToListAsync();
        }

        public async Task<List<Book>> GetBooks([Service] AppDbContext context)
        {
            return await context.Books.Include(b => b.Author).Include(b => b.Publisher).ToListAsync();
        }

        public async Task<List<Publisher>> GetPublishers([Service] AppDbContext context)
        {
            return await context.Publishers.Include(p => p.Books).ToListAsync();
        }
    }
}