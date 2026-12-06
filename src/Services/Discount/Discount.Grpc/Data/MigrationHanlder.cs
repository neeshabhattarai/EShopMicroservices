using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Discount.Grpc.Data;

public static class MigrationHanlder
{
    public static async Task<IApplicationBuilder> UseMigration(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DiscountDbContext>();
        await dbContext.Database.MigrateAsync();
        return app;

    }
    
}
