using Auth.Applicaton.Services;

namespace Auth.API;

public static class ExtensionMethod
{
    public static async Task CreateFirstUser(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();
        await seeder.SeedAsync();
    }
}
