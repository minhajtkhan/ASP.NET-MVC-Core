using Microsoft.EntityFrameworkCore;
using MVC_DatabaseCRUD.Models;
namespace MVC_DatabaseCRUD
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AspnetmvccoreContext>(options => options.UseSqlServer(
                    builder.Configuration.GetConnectionString("dbcs")
                ));
            builder.Services.AddDistributedMemoryCache(); // where session data is stored
            builder.Services.AddSession(options => {
                options.IdleTimeout = TimeSpan.FromMinutes(30); // auto logout after 30 min of inactivity
                options.Cookie.HttpOnly = true; // JavaScript cannot read the cookie
                options.Cookie.IsEssential = true; // works even without cookie consent
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseSession();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
