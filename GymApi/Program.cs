using Edzoterem.Models;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace Edzoterem;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDbContext<GymdbContext>(options =>
            options.UseMySQL(builder.Configuration.GetConnectionString("Mysql")!)
        );
        
        // Add services to the container.
        builder.Services.AddAuthorization();

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        // Turn off the automatic English 400 response, so the controller
        // can send its own Hungarian { message, result } response instead
        builder.Services.AddControllers()
            .ConfigureApiBehaviorOptions(o => o.SuppressModelStateInvalidFilter = true);
        
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();
        
        app.MapControllers();
        
        app.Run();
    }
}