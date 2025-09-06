using Microsoft.EntityFrameworkCore;
using MVC_Project.BLL.Service.Departments;
using MVC_Project.DAL;
using MVC_Project.DAL.Interfaces;
using MVC_Project.DAL.Persistence.Data;
using MVC_Project.DAL.Persistence.UnitOfWork;
using MVC_Project.PL.Extentions;

namespace MVC_Project.PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Configure Services
            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddPersistenceServices(builder.Configuration);
            builder.Services.AddScoped<IDepartmentService, DepartmentService>();

            #endregion
            var app = builder.Build();

            #region Initialize Database

            app.InitializeDatabase(); // Initialize and seed the database

            #endregion


            #region Configure 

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
            #endregion

            app.Run();
        }
    }
}
