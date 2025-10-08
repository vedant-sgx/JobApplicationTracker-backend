
using Microsoft.EntityFrameworkCore;
using JobApplicationTracker.Services.Interfaces;
using JobApplicationTracker.Services.Implementations;

namespace JobApplicationTracker
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            //Dependency Injection of DbContext with SQL Server
            builder.Services.AddDbContext<Data.ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            //Dependency Injection for Services
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IApplicationService, ApplicationService>();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                policy => policy.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod().AllowAnyMethod().WithOrigins("http://localhost:4200"));
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                //Swagger
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors("AllowAll");

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
