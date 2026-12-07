using Company.DataAccess.Data.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Company.Presentation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region DI Container
            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<CompanySystemDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            }); 


            #endregion

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts(); // MiddleWare that make sure all requests secured in the deployment https
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles(); // Get all static files , then use routing
            app.UseRouting();
             
            //app.UseAuthentication(); // Login

            //app.UseAuthorization(); // Roles (What Can Access )

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}


/*
 * 
 */