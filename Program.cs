using HW4.Contexts;
using Microsoft.EntityFrameworkCore;
using HW4.Extensions;

namespace HW4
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

            builder.Services.AddApplicationServices();

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            app.UseSession(); 
            app.UseStaticFiles(); 

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
