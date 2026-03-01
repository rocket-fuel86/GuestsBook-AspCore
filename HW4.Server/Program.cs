using HW4.Server.Contexts;
using Microsoft.EntityFrameworkCore;
using HW4.Server.Extensions;

namespace HW4.Server
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession();

            string? connection = builder.Configuration.GetConnectionString("DefaultConnection");
            builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connection));

            builder.Services.AddRepositories();

            builder.Services.AddControllers();

            var app = builder.Build();

            app.UseSession();
            app.UseStaticFiles();
            app.UseRouting();

            app.MapControllers();

            app.MapFallbackToFile("index.html");

            app.Run();
        }
    }
}
