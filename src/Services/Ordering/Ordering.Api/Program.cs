using Carter;
using Microsoft.EntityFrameworkCore;
using Ordering.Domain.Entity;
using Ordering.Infastructure.Messaging;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCarter();
builder.Services.AddApi().AddInfastructure().AddApplication();
var rabbitMQConnection = await RabbitMQConnectionProvider.CreateAsync();
Console.WriteLine($"${rabbitMQConnection.IsOpen}");
builder.Services.AddSingleton<IConnection>(rabbitMQConnection);
builder.Services.AddHostedService<OrderConfirmedConsumer>();
builder.Services.AddDbContext<OrderDbContext>(options => options.UseInMemoryDatabase(databaseName: "Order"));
var app = builder.Build();
app.MapCarter();
app.UseSwagger();
app.UseSwaggerUI();
app.Run();
