using ApiKeyTest.Context.SalaryAPI.Data;
using ApiKeyTest.Middleware;
using ApiKeyTest.Service;
using Microsoft.EntityFrameworkCore;

namespace ApiKeyTest
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // 1. DbContext
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // 2. Add HttpClient for middleware API key fetch
            builder.Services.AddHttpClient();

            // 3. Register EmployeeService
            builder.Services.AddScoped<EmployeeService>();

            // 4. Controllers and Swagger
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Middleware pipeline configuration
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            // 5. Add API Key Middleware here
            app.UseApiKeyMiddleware();

            app.MapControllers();

            app.Run();
        }
    }
}
