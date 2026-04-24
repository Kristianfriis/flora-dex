using FloraDex.Web.Api.Endpoints;
using FloraDex.Web.Application;
using FloraDex.Web.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddAntiforgery();

builder.AddApplication();
builder.AddInfrastructure();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAntiforgery();

app.UseHttpsRedirection();

app.MapUserEndpoints();
app.MapPlantEndpoints();

app.UseFileServer();

app.Run();