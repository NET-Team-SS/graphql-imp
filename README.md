# GraphQL Book Management API

## Overview

This project is a Book Management API built with ASP.NET Core, Entity Framework Core, and HotChocolate for GraphQL. It demonstrates how to use GraphQL queries and mutations to manage authors, books, and publishers, with a modern API structure and developer tooling.

---

## What is GraphQL?

GraphQL is a query language for APIs and a runtime for executing those queries. It allows clients to request exactly the data they need, making APIs flexible and efficient. Unlike REST, GraphQL exposes a single endpoint and lets clients specify the shape of the response.

## What is HotChocolate?

[HotChocolate](https://chillicream.com/docs/hotchocolate) is a popular .NET GraphQL server library. It provides:

- Schema-first and code-first GraphQL APIs
- Strong type safety
- Middleware and resolver support
- Developer tools like Banana Cake Pop

---

## Project Structure

```
GraphQL/
├── Controllers/           # (Optional) REST controllers
├── Data/
│   └── AppDbContext.cs   # Entity Framework Core DB context
├── GraphQL/
│   ├── Mutation.cs       # GraphQL mutation resolvers
│   ├── Query.cs          # GraphQL query resolvers
│   └── Resolvers/        # Field resolvers (optional)
├── Model/
│   ├── Author.cs         # Author entity
│   ├── Book.cs           # Book entity
│   └── Publisher.cs      # Publisher entity
├── Migrations/           # EF Core migration files
├── Program.cs            # ASP.NET Core startup
├── appsettings.json      # Configuration
└── ...                   # Other files
```

---

## How to Run & Set Up

### 1. Install Dependencies

- .NET 8 SDK or later
- SQL Server (or update connection string for your DB)

### 2. Run EF Core Migration

To create the database tables, run:

```sh
# In the project directory
# Add a migration (if not already present)
dotnet ef migrations add InitialCreate
# Update the database
dotnet ef database update
```

This will create the tables for Author, Book, and Publisher.

### 3. Run the API

```sh
dotnet run
```

The API will be available at `https://localhost:7241/graphql/`.

---

## Banana Cake Pop

Banana Cake Pop is a modern GraphQL IDE included with HotChocolate. It lets you:

- Explore the schema
- Run queries and mutations
- View documentation

**How to use:**

- Open your browser and go to: [https://localhost:7241/graphql/](https://localhost:7241/graphql/)
- You will see the Banana Cake Pop UI for interactive GraphQL development.

---

## Sample Queries & Mutations

### Get Book by ID

```graphql
query {
  getBookById(id: 3) {
    id
    title
    author {
      name
    }
    publisher {
      name
    }
  }
}
```

### Get All Books

```graphql
query {
  books {
    id
    title
    author {
      id
      name
    }
    publisher {
      id
      name
    }
  }
}
```

### Filter Books

```graphql
query {
  filterBooks(
    bookName: "Harry"
    authorName: "J. K. Rowling"
    publisherName: "JK publisher"
  ) {
    id
    title
    author {
      id
      name
    }
    publisher {
      id
      name
    }
  }
}
```

### Add Book

```graphql
mutation {
  addBook(title: "Ambiginious", authorId: 6, publisherId: 4) {
    id
    title
    authorId
    publisherId
  }
}
```

### Delete Book

```graphql
mutation {
  deleteBook(id: 8)
}
```

---

## Example Entity Models

- **Author.cs**
  ```csharp
  public class Author {
      public int Id { get; set; }
      public string Name { get; set; }
      public ICollection<Book> Books { get; set; }
  }
  ```
- **Book.cs**
  ```csharp
  public class Book {
      public int Id { get; set; }
      public string Title { get; set; }
      public int AuthorId { get; set; }
      public Author Author { get; set; }
      public int PublisherId { get; set; }
      public Publisher Publisher { get; set; }
  }
  ```
- **Publisher.cs**
  ```csharp
  public class Publisher {
      public int Id { get; set; }
      public string Name { get; set; }
      public ICollection<Book> Books { get; set; }
  }
  ```

---

## GraphQL Query & Mutation Structure

- **Query.cs**: Contains all query resolvers (get by id, filter, list)
- **Mutation.cs**: Contains all mutation resolvers (add, delete)

---

## Setup Checklist

1. Clone the repo
2. Update `appsettings.json` with your SQL Server connection string
3. Run migrations to create tables
4. Start the API
5. Open Banana Cake Pop at [https://localhost:7241/graphql/](https://localhost:7241/graphql/)
6. Use sample queries and mutations to test

---

## More Info

- [GraphQL Official Site](https://graphql.org/)
- [HotChocolate Docs](https://chillicream.com/docs/hotchocolate)
- [Banana Cake Pop](https://chillicream.com/docs/bananacakepop)

---
