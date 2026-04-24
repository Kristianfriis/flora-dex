using System;
using FloraDex.Web.Application.Interfaces;
using FloraDex.Web.Infrastructure.External;
using FloraDex.Web.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FloraDex.Web.Infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructure(this WebApplicationBuilder builder)
    {
        //services.AddDbContext<ApplicationDbContext>(options =>
        //options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase("FloraDexDb"));

        // This is the magic line that lets your Application Layer use the DB 
        // without knowing EF Core exists.
        builder.Services.AddScoped<IApplicationDbContext>(provider =>
           provider.GetRequiredService<ApplicationDbContext>());

        builder.Services.AddSingleton<AiConnector>();
        builder.Services.AddSingleton<IImageRepository, ImageRepository>();
    }
}
