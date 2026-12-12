using Microsoft.Extensions.DependencyInjection;
namespace Ordering.Api;

public static class DependencyInjection
{
public static IServiceCollection AddApi(this IServiceCollection service)
    {
        return service;
    }
}
