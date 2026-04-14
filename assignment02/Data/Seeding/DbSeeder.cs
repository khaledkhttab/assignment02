using assignment02.Data.WebApplication1.Data;
using assignment02.Entities;
using System.Text.Json;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (!context.Categories.Any())
        {
            var json = File.ReadAllText("Data/Seeding/Categories.json");
            var data = JsonSerializer.Deserialize<List<Category>>(json);

            await context.Categories.AddRangeAsync(data);
            await context.SaveChangesAsync();
        }
    }
}