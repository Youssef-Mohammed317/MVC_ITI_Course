using Demo.Filters;
using Demo.Models;
using Demo.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Demo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // framwork service
            // built in service
            // Add services to the container.

            builder.Services.AddDbContext<ITIContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("cs"));

            });

            builder.Services.AddIdentity<ApplicationUser,IdentityRole>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireUppercase = false;
                options.Password.RequiredLength = 4;
                options.Password.RequireNonAlphanumeric = false;
            }).AddEntityFrameworkStores<ITIContext>();

            builder.Services.AddControllersWithViews();
            //builder.Services.AddControllersWithViews(option =>
            //{
            //    option.Filters.Add(new HandleErrorAttribute()); // over all app
            //});

            builder.Services.AddSession((options) =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
            });


            // custom service "Register"
            //builder.Services.AddSingleton<IDepartmentRepository, DepartmentRepository>();
            //builder.Services.AddTransient<IDepartmentRepository, DepartmentRepository>();

            builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            builder.Services.AddScoped<IStudentRepository, StudentRepository>();



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseSession();

            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();

            //app.MapControllerRoute("route1", "/R1", new
            //{
            //    controller = "Route",
            //    action = "Method1"
            //});

            //app.MapControllerRoute("route2", "/R2", new
            //{
            //    controller = "Route",
            //    action = "Method2"
            //});

            //app.MapControllerRoute("route1", "/R1/{name}/{age:int}/{color?}", new
            //{
            //    controller = "Route",
            //    action = "Method1"
            //});
            //app.MapControllerRoute("route1", "/R1/{name}/{age:int}/{color = blue}", new
            //{
            //    controller = "Route",
            //    action = "Method1"
            //});
            //app.MapControllerRoute("route2", "/{controller = Route}/{action = Method1}");



            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
