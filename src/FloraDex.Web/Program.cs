using System.Net;
using FloraDex.Web.Api.Dto;
using FloraDex.Web.Api.Endpoints;
using FloraDex.Web.Application.Services;
using FloraDex.Web.Domain.Errors;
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

app.MapPost("/analyzeplant", async (IFormFile file, [FromForm] string language, [FromServices] AiConnector aiConnector) =>
{
    if (file == null || file.Length == 0)
        return Results.BadRequest("No file uploaded.");

    if (string.IsNullOrEmpty(language))
        language = "en-US";

    using var ms = new MemoryStream();
    await file.CopyToAsync(ms);
    byte[] fileBytes = ms.ToArray();

    var result = await aiConnector.GetPlantInfo(fileBytes, language);

    if(result.IsFailed)
    {
        var error = result.Errors.First();
        if (error is OverLoadAiError)
        {
            return Results.StatusCode((int)HttpStatusCode.ServiceUnavailable);
        }
        else if (error is NoResponseFromAiError)
        {
            return Results.StatusCode((int)HttpStatusCode.BadGateway);
        }
        else
        {
            return Results.Problem("An unexpected error occurred while processing the image.");
        }
    }

    return Results.Ok(result.Value);
})
.WithTags("Plants")
.DisableAntiforgery()
.Accepts<IFormFile>("multipart/form-data")
.Produces<AnalyzePlantResponseDto>()
.ProducesProblem(StatusCodes.Status503ServiceUnavailable)
.ProducesProblem(StatusCodes.Status502BadGateway);

app.UseFileServer();

app.Run();