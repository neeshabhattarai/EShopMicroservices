using Discount.Grpc.Data;
using Microsoft.EntityFrameworkCore;
using Mapster;
using Discount.Grpc.Services;
// using Discount.Grpc.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<DiscountDbContext>(options =>
  options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddMapster();
// Add services to the container.
builder.Services.AddGrpc();
var app = builder.Build();
await app.UseMigration();
app.MapGrpcService<DiscountService>();
// Configure the HTTP request pipeline.
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
