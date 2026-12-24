using Microsoft.Extensions.DependencyInjection;
namespace Ordering.Api;

public static class DependencyInjection
{
public static IServiceCollection AddApi(this IServiceCollection service)
    {
        service.AddEndpointsApiExplorer();
        service.AddMediatR(options => options.RegisterServicesFromAssembly(typeof(Program).Assembly));
        service.AddSwaggerGen();
        return service;
    }
}
