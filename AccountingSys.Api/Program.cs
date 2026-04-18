
using AccountingSys.BLL.Services;
using AccountingSys.DAL;
using AccountingSys.DAL.Data.Contexts;
using AccountingSys.Domain.DAL.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace AccountingSys.Api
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
            builder.Services.AddDbContext<AccountingDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            // Allow DI For Unit Of Work
            builder.Services.AddScoped<IUnitOfWork,UnitOfWork>();

            // Allow DI For Account Service
            builder.Services.AddScoped<AccountService>();

            // Allow DI For Journal Service
            builder.Services.AddScoped<JournalService>();

            // Allow DI For Report Service

            builder.Services.AddScoped<ReportingService>();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
            });

            var app = builder.Build();

            app.UseCors("AllowAll");
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            //app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
