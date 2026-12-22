using ClinicMangement.Data;
using ClinicMangement.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace ClinicMangement.DataSeed
{
    public class ClinicDataSeeder
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public static async Task SeedAsync(ClinicDbContext context, string seedFolder)
        {
            await SeedFromJsonAsync<Clinic>(context, seedFolder, "clinics.json");
        }

        public static async Task SeedFromJsonAsync<T>(ClinicDbContext context, string seedFolder, string fileName)
            where T : class
        {
            var table = context.Set<T>();
            if (await table.AnyAsync()) return;

            var path = Path.Combine(seedFolder, fileName);
            if (!File.Exists(path)) return;

            await using var stream = File.OpenRead(path);
            var items = await JsonSerializer.DeserializeAsync<List<T>>(stream, JsonOptions);
            if (items == null || items.Count == 0) return;

            var keyProperties = context.Model.FindEntityType(typeof(T))!.FindPrimaryKey()!.Properties;
            foreach (var item in items)
            {
                foreach (var key in keyProperties)
                {
                    if (key.ClrType == typeof(int))
                    {
                        key.PropertyInfo!.SetValue(item, 0);
                    }
                }
            }

            await table.AddRangeAsync(items);
            await context.SaveChangesAsync();
        }
    }
}

