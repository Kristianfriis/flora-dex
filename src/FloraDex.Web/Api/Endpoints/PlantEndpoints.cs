using System;
using System.Net;
using FloraDex.Web.Api.dto;
using FloraDex.Web.Api.Dto;
using FloraDex.Web.Api.Mappers;
using FloraDex.Web.Application.Interfaces;
using FloraDex.Web.Application.Services;
using FloraDex.Web.Domain.Entities;
using FloraDex.Web.Domain.Errors;
using FloraDex.Web.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FloraDex.Web.Api.Endpoints;

public static class PlantEndpoints
{
    public static void MapPlantEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/plant").WithTags("Plant");

        group.MapGet("/", async (Guid? userId, PlantService plantService) =>
        {
            if (userId is not null)
            {
                var userPlants = await plantService.GetUserPlantsAsync(userId.Value);
                return Results.Ok(userPlants.Select(p => p.ToDto()));
            }

            // Logic for getting ALL plants if no userId is provided
            var allPlants = await plantService.GetAllPlantsAsync();
            return Results.Ok(allPlants.Select(p => p.ToDto()));
        })
        .WithName("GetPlants")
        .Produces<List<PlantDto>>();

        group.MapGet("/lookup", async (Guid? userId, PlantService plantService) =>
        {
            if (userId is not null)
            {
                var userPlants = await plantService.GetUserPlantsAsync(userId.Value);
                return Results.Ok(userPlants.Select(p => p.ToLookupDto()));
            }

            // Logic for getting ALL plants if no userId is provided
            var allPlants = await plantService.GetAllPlantsAsync();
            return Results.Ok(allPlants.Select(p => p.ToLookupDto()));
        })
        .WithName("GetPlantLookups")
        .Produces<List<PlantLookupDto>>();

        group.MapGet("/{id:long}", async (long id, IApplicationDbContext db) =>
        {
            var plant = await db.Plants.FindAsync(id);
            return plant is not null ? Results.Ok(plant.ToDto()) : Results.NotFound();
        })
        .WithName("GetPlant");

        // POST: Create a plant for a user
        group.MapPost("/", async ([FromForm] AddPlantRequestDto request, IApplicationDbContext db, IImageRepository imageRepository) =>
        {
            // 1. Validation
            // TODO:
            // var userExists = await db.Users.AnyAsync(u => u.Id == request.UserId);
            // if (!userExists) return Results.BadRequest("User does not exist.");

            if(request.Image is null)
                return Results.BadRequest("Missing image in request");

            // 2. Handle the Image
            var saveResult = await imageRepository.SaveImageToBlob(request.Image);

            if(saveResult.IsFailed)
                return Results.InternalServerError("Failed to save image");

            // 3. Map to Entity
            var plant = new Plant
            {
                PlantName = request.PlantName,
                Description = request.Description,
                CareInstructions = request.CareInstructions,
                ImageUrl = saveResult.Value,
                UserId = request.UserId
            };

            db.Plants.Add(plant);
            await db.SaveChangesAsync();

            return Results.Created($"/plant/{plant.Id}", plant.ToDto());
        })
        .DisableAntiforgery() // Required for some local testing tools with forms
        .Accepts<AddPlantRequestDto>("multipart/form-data")
        .WithName("CreatePlant")
        .Produces<PlantDto>(StatusCodes.Status201Created);

        group.MapPut("/{id:long}", async (long id, [FromBody] PlantDto plantDto, IApplicationDbContext db) =>
        {
            var plant = await db.Plants.FindAsync(id);

            if (plant is null) return Results.NotFound();

            // Update properties
            plant.PlantName = plantDto.PlantName;
            plant.Description = plantDto.Description;
            plant.CareInstructions = plantDto.CareInstructions;
            plant.ImageUrl = plantDto.ImageUrl;
            // Usually, we don't allow changing the UserId (owner) in a simple PUT

            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .WithName("UpdatePlant")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:long}", async (long id, IApplicationDbContext db) =>
        {
            var plant = await db.Plants.FindAsync(id);

            if (plant is null) return Results.NotFound();

            db.Plants.Remove(plant);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .WithName("DeletePlant")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound);

        app.MapPost("/analyzeplant", async (IFormFile file, [FromForm] string language, [FromServices] PlantService plantService) =>
        {
            if (file == null || file.Length == 0)
                return Results.BadRequest("No file uploaded.");

            if (string.IsNullOrEmpty(language))
                language = "en-US";

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            byte[] fileBytes = ms.ToArray();

            var result = await plantService.GetPlantInfo(fileBytes, language);

            if (result.IsFailed)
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
    }
}
