using BookStore.Service.Grpc;
using Grpc.Net.Client;
using Xunit;

namespace BookStore.IntegrationTests
{
    public class GrpcBooksTests
    {
        [Fact]
        public async Task GetBooks_ReturnsList()
        {
           // Should Run the server on 7104 at this time
            using var channel = GrpcChannel.ForAddress("https://localhost:7104");
            var client = new BooksGrpc.BooksGrpcClient(channel);

            var reply = await client.GetBooksAsync(new GetBooksRequest());

            Assert.NotNull(reply);
            Assert.True(reply.Books.Count >= 0);
        }

        [Fact]
        public async Task CreateThenGet_Works()
        {
            using var channel = GrpcChannel.ForAddress("https://localhost:7104");
            var client = new BooksGrpc.BooksGrpcClient(channel);

            var created = await client.CreateBookAsync(new CreateBookRequest
            {
                Title = "gRPC Test Book",
                Author = "Tester",
                Price = "12.34",
                Quantity = 3,
                TypeId = 1,
                UserId = 1
            });

            Assert.True(created.BookId > 0);

            var fetched = await client.GetBookByIdAsync(new GetBookByIdRequest
            {
                BookId = created.BookId
            });

            Assert.Equal("gRPC Test Book", fetched.Title);
            Assert.Equal("12.34", fetched.Price);
        }
    }
}



/*using BookStore.Service.Grpc;
using Grpc.Net.Client;
using Xunit;

namespace BookStore.IntegrationTests
{
    public class GrpcBooksTests
    {
        Helper method: create a channel that bypasses SSL validation(local development only)
        private static BooksGrpc.BooksGrpcClient CreateClient()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };

            var channel = GrpcChannel.ForAddress("https://localhost:7104",
                new GrpcChannelOptions { HttpHandler = handler });

            return new BooksGrpc.BooksGrpcClient(channel);
        }

        [Fact]
        public async Task GetBooks_ReturnsList()
        {
            var client = CreateClient();

            var reply = await client.GetBooksAsync(new GetBooksRequest());

            Assert.NotNull(reply);
            Assert.True(reply.Books.Count >= 0);
        }

        [Fact]
        public async Task CreateThenGet_Works()
        {
            var client = CreateClient();

            var created = await client.CreateBookAsync(new CreateBookRequest
            {
                Title = "gRPC Test Book",
                Author = "Tester",
                Price = "12.34",
                Quantity = 3,
                TypeId = 1,
                UserId = 1
            });

            Assert.True(created.BookId > 0);

            var fetched = await client.GetBookByIdAsync(new GetBookByIdRequest
            {
                BookId = created.BookId
            });

            Assert.Equal("gRPC Test Book", fetched.Title);
            Assert.Equal("12.34", fetched.Price);
        }
    }
}*/