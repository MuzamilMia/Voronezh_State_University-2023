using BookStore.BL.Auth;
using BookStore.BL.Books;
using BookStore.DataAccess;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();     
builder.Services.AddSwaggerGen();               

// PostgreSQL
builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// BL
builder.Services.AddScoped<IBooksManager, BooksProvider>();
builder.Services.AddScoped<IAuthProvider, AuthProvider>();

//For gRPC
builder.Services.AddGrpc();

var app = builder.Build();

// Swagger middleware (add BEFORE MapControllerRoute)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

//for gRPC
app.MapGrpcService<BookStore.Service.Grpc.BooksGrpcService>();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
