using GraphQL.Data;
using GraphQL.GraphQL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddTypeExtension<GraphQL.GraphQL.Resolvers.AuthorResolvers>()
    .AddTypeExtension<GraphQL.GraphQL.Resolvers.BookResolvers>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    // Banana Cake Pop is included in HotChocolate.AspNetCore v12+ via Playground/GraphiQL endpoint mapping
    // Map the Banana Cake Pop UI at /banana
    app.MapGet("/banana", context =>
    {
        context.Response.Redirect("/graphql", permanent: false);
        return Task.CompletedTask;
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Map GraphQL endpoint
app.MapGraphQL();

app.MapControllers();

app.Run();
