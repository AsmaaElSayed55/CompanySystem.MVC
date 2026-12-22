using Company.BusinessLogic;
using Company.BusinessLogic.Mappings;
using Company.BusinessLogic.Services.Classes;
using Company.BusinessLogic.Services.Interfaces;
using Company.DataAccess.Data.Contexts;
using Company.DataAccess.Data.Repositories.Classes;
using Company.DataAccess.Data.Repositories.Interfaces;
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

            builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>(); // Registering the DepartmentRepository with the DI container
            builder.Services.AddScoped<IDepartmentService, DepartmentService>(); // Registering the DepartmentService with the DI container
            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

            // Add AutoMapper
            // Allow Dependency Injection to use AutoMapper in the project

            builder.Services.AddAutoMapper(Mapping=>Mapping.AddProfile(new MappingProfile()));

            //builder.Services.AddAutoMapper(cfg=> { },typeof(DataAccessLayerAssemblyReference).Assembly); // arrive to project of mapping profile and scan all profile classes in the assembly
            // Profile class will be scanned automatically from the assembly and registered in the DI container
            // Create a Profile class that inherits from AutoMapper.Profile and define the mapping configuration in the constructor of the Profile class.

            builder.Services.AddScoped<IEmployeeService, EmployeeService>();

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
