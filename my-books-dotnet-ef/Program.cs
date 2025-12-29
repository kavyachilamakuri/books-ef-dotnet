using my_books_dotnet_ef.Data;
using Microsoft.SqlServer.Server;
using Microsoft.EntityFrameworkCore;
using my_books_dotnet_ef.Data.Models;
using my_books_dotnet_ef.Data.Services;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();
builder.Services.AddSwaggerUI();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnectionString")));
builder.Services.AddTransient<BooksService>();
builder.Services.AddTransient<AuthorsService>();
builder.Services.AddTransient<PublisherService>();
var app = builder.Build();
//AppDbInitializer.Seed(app);

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapSwaggerUI();
}                                     

app.UseHttpsRedirection();
app.UseAuthorization();
app.ConfigureBuildInExceptionHandler();
app.MapControllers();
app.Run();
