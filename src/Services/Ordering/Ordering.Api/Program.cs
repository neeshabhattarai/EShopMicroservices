using Carter;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCarter();
builder.Services.AddApi().AddInfastructure().AddApplication();
builder.Services.AddDbContext<OrderDbContext>(options => options.UseInMemoryDatabase(databaseName:$"{Guid.NewGuid()}-Order"));
var app = builder.Build();
app.MapCarter();
app.UseSwagger();
app.UseSwaggerUI();
app.Run();
