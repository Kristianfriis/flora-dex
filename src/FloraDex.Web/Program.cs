using FloraDex.Web.dto;
using FloraDex.Web.Endpoints;
using FloraDex.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddAntiforgery();

builder.Services.AddSingleton<AiConnector>();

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

app.MapPost("/analyzeplant", async (IFormFile file, string language, [FromServices] AiConnector aiConnector) =>
{
    if (file == null || file.Length == 0)
        return Results.BadRequest("No file uploaded.");

    if (string.IsNullOrEmpty(language))
        language = "en-US";

    using var ms = new MemoryStream();
    await file.CopyToAsync(ms);
    byte[] fileBytes = ms.ToArray();

    var result = await aiConnector.GetPlantInfo(fileBytes, language);

    return Results.Ok(result);
})
.WithTags("Plants")
.DisableAntiforgery()
.Accepts<IFormFile>("multipart/form-data")
.Produces<AnalyzePlantResponseDto>();

app.UseFileServer();

app.Run();