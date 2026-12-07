
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddMediatR(c =>
{
    c.RegisterServicesFromAssembly(typeof(Program).Assembly);
    c.AddOpenBehavior(typeof(ValidatorBehaviour<,>));
    c.AddOpenBehavior(typeof(LoggerGlobal<,>));
});
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);
builder.Services.AddMarten(opt =>
{
    opt.Connection(builder.Configuration.GetConnectionString("Default")!);
    opt.Schema.For<ShoppingCart>().Identity(x => x.UserName);
}).UseLightweightSessions();
builder.Services.AddCarter();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddScoped<IBasketRepository, BasketRepository>();
builder.Services.AddExceptionHandler<CustomExceptionHandler>();
builder.Services.Decorate<IBasketRepository, CachedBasketRepository>();
builder.Services.AddStackExchangeRedisCache(opt =>
opt.Configuration = builder.Configuration.GetConnectionString("Redis")!);
builder.Services.AddHealthChecks().AddNpgSql(builder.Configuration.GetConnectionString("Default")!)
  .AddRedis(builder.Configuration.GetConnectionString("Redis")!);

//   Grpc Services and trust the certificate
builder.Services.AddGrpcClient<DiscountProtoService.DiscountProtoServiceClient>(options =>
options.Address = new Uri(builder.Configuration["GrpcSettings:DiscountUrl"]!)
);
// .ConfigurePrimaryHttpMessageHandler(() =>
//     new HttpClientHandler
//     {
//         ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
//     }
// );

var app = builder.Build();
app.UseExceptionHandler();
app.MapCarter();
app.UseSwagger();
app.UseSwaggerUI();
app.UseHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});
app.Run();
