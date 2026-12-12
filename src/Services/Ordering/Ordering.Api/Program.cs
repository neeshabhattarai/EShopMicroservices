var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
builder.Services.AddApi().AddInfastructure().AddApplication();

app.MapGet("/", () => "Hello World!");

app.Run();
