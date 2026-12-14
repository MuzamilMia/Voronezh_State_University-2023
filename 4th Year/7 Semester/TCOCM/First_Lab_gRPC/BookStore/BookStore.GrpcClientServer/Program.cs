using BookStore.Service.Grpc;
using Grpc.Net.Client;

Console.WriteLine("=== gRPC Client Server Starting ===");

// Bypass SSL certificate for local development (same as in the tests)
var handler = new HttpClientHandler
{
    ServerCertificateCustomValidationCallback =
        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
};

using var channel = GrpcChannel.ForAddress("https://localhost:7104",
    new GrpcChannelOptions { HttpHandler = handler });

var client = new BooksGrpc.BooksGrpcClient(channel);

try
{
    // 1. GetBooks
    Console.WriteLine("\n[1] Fetching book list via gRPC...");
    var reply = await client.GetBooksAsync(new GetBooksRequest());
    Console.WriteLine($"Success! Found {reply.Books.Count} books:");
    foreach (var b in reply.Books)
    {
        Console.WriteLine($"  - [{b.BookId}] {b.Title} by {b.Author} | Price: {b.Price}");
    }

    // 2.  CreateBook
    Console.WriteLine("\n[2] Creating a new book via gRPC...");
    var created = await client.CreateBookAsync(new CreateBookRequest
    {
        Title = "Microservices Patterns",
        Author = "Chris Richardson",
        Price = "45.99",
        Quantity = 10,
        TypeId = 1,
        UserId = 1
    });
    Console.WriteLine($"Success! Created Book ID = {created.BookId}");

    // 3.  GetBookById
    Console.WriteLine($"\n[3] Fetching the newly created book (ID: {created.BookId})...");
    var fetched = await client.GetBookByIdAsync(new GetBookByIdRequest { BookId = created.BookId });
    Console.WriteLine($"Success! Retrieved: {fetched.Title} | {fetched.Author} | {fetched.Price}");

    Console.WriteLine("\n=== gRPC Interaction Completed Successfully ===");
}
catch (Exception ex)
{
    Console.WriteLine($"\nError: {ex.Message}");
}