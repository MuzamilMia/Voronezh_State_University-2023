using BookStore.BL.Books;
using BookStore.BL.Books.Entities;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace BookStore.Service.Grpc
{
    public class BooksGrpcService : BooksGrpc.BooksGrpcBase
    {
        private readonly IBooksManager _booksManager;
        private readonly ILogger<BooksGrpcService> _logger;

        public BooksGrpcService(IBooksManager booksManager, ILogger<BooksGrpcService> logger)
        {
            _booksManager = booksManager;
            _logger = logger;
        }

        public override async Task<GetBooksReply> GetBooks(
            GetBooksRequest request,
            ServerCallContext context)
        {
            var books = await _booksManager.GetAllAsync();

            var reply = new GetBooksReply();
            foreach (var b in books)
            {
                reply.Books.Add(MapToReply(b));
            }
            return reply;
        }

        public override async Task<BookReply> GetBookById(
            GetBookByIdRequest request,
            ServerCallContext context)
        {
            var book = await _booksManager.GetByIdAsync(request.BookId);
            if (book == null)
            {
                throw new RpcException(new Status(
                    StatusCode.NotFound, $"Book {request.BookId} not found"));
            }
            return MapToReply(book);
        }

        public override async Task<CreateBookReply> CreateBook(
            CreateBookRequest request,
            ServerCallContext context)
        {
            if (!decimal.TryParse(request.Price, out var price))
            {
                throw new RpcException(new Status(
                    StatusCode.InvalidArgument, "Price must be a valid decimal"));
            }

            var model = new BookBL
            {
                Title = request.Title,
                Author = request.Author,
                Price = price,
                Quantity = request.Quantity,
                TypeId = request.TypeId == 0 ? 1 : request.TypeId,
                UserId = request.UserId == 0 ? 1 : request.UserId,
                CreateDate = DateTime.UtcNow
            };

            var newId = await _booksManager.CreateAsync(model);
            _logger.LogInformation("gRPC created book {BookId}", newId);

            return new CreateBookReply { BookId = newId };
        }

        public override async Task<DeleteBookReply> DeleteBook(
            DeleteBookRequest request,
            ServerCallContext context)
        {
            var existing = await _booksManager.GetByIdAsync(request.BookId);
            if (existing == null)
            {
                return new DeleteBookReply { Success = false };
            }

            await _booksManager.DeleteAsync(request.BookId);
            return new DeleteBookReply { Success = true };
        }

        private static BookReply MapToReply(BookBL b)
        {
            return new BookReply
            {
                BookId = b.BookId,
                Title = b.Title,
                Author = b.Author,
                Price = b.Price.ToString(System.Globalization.CultureInfo.InvariantCulture),
                Quantity = b.Quantity,
                CreateDate = Timestamp.FromDateTime(
                    DateTime.SpecifyKind(b.CreateDate, DateTimeKind.Utc)),
                TypeId = b.TypeId,
                TypeName = b.TypeName ?? string.Empty,
                UserId = b.UserId,
                UserName = b.UserName ?? string.Empty
            };
        }
    }
}