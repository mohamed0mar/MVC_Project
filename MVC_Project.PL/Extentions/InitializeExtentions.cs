using MVC_Project.DAL.Interfaces;

namespace MVC_Project.PL.Extentions
{
    public static class InitializeExtentions
    {
        public static IApplicationBuilder InitializeDatabase(this IApplicationBuilder app)
        {
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var dbInitializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
                dbInitializer.Initialize();
                dbInitializer.SeedData();
            }
            return app;
        }
    }
}
