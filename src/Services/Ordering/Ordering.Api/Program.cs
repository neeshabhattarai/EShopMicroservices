using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMediatR(c =>
{
    c.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

builder.Services.AddDbContext<OrderDbContext>(options => options.UseInMemoryDatabase(databaseName:$"{Guid.NewGuid()}-Order"));
var app = builder.Build();
builder.Services.AddApi().AddInfastructure().AddApplication();

app.MapGet("/", () => "Hello World!");
app.Run();
