using finalProject.Data;
using Microsoft.EntityFrameworkCore;
namespace finalProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<finalProjectContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("finalProjectContext") ?? throw new InvalidOperationException("Connection string 'finalProjectContext' not found.")));

            // Add services to the container.
            builder.Services.AddRazorPages();

            var app = builder.Build();
            //calling the SeedData.cs
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                finalProject.Models.SeedData.Initialize(services);
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();


            app.Run();
        }
    }
}
