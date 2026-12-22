using ClinicMangement.Data;
using ClinicMangement.DataSeed;
using ClinicMangement.Mapper;
using ClinicMangement.Repos.Class;
using ClinicMangement.Repos.Interfaces;
using ClinicMangement.Survices.Clinics;
using Microsoft.EntityFrameworkCore;

namespace ClinicMangement
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<ClinicDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddAutoMapper(config => config.AddProfile(new Mapping()));
            builder.Services.AddScoped(typeof(IGenericRepo<>), typeof(GenericRepo<>));
            builder.Services.AddScoped<IClinicSurvice, ClinicSurvice>();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
                await context.Database.MigrateAsync();

                var folder = Path.Combine(AppContext.BaseDirectory, "DataSeed");
                await ClinicDataSeeder.SeedAsync(context, folder);
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            await app.RunAsync();
        }
    }
}
