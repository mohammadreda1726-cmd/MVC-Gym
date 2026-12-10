using Microsoft.EntityFrameworkCore;
using MVC___Session_1.Context;
using MVC___Session_1.CustomMiddlwares;
using MVC___Session_1.Repositoriies;
using MVC___Session_1.Repositoriies.Classes;
using MVC___Session_1.Repositoriies.Interfaces;

namespace MVC___Session_1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            // Service Registration
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IPlanRepository, PlanRepository>(); // Dependency Injection
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>(); // Dependency Injection

            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                //options.UseSqlServer(builder.Configuration.GetConnectionString("ConnectionStrings")["DefaultConnection"]);
                //options.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConnection"]);
            });

            var app = builder.Build();

            #region Custom Middlwares

            //app.Use(async (context, next) =>
            //{
            //    // 1) Step 01
            //    Console.WriteLine("Hello");
            //    await next(context);
            //    Console.WriteLine("Bye");
            //});

            app.UseMiddleware<RequestTimingMiddlware>();

            #endregion

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
