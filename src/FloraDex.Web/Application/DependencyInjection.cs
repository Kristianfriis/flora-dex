using System;
using FloraDex.Web.Application.Services;

namespace FloraDex.Web.Application;

public static class DependencyInjection
{
    public static void AddApplication(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<PlantService>();
    }
}
