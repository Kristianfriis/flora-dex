using System;
using FloraDex.Web.Api.Dto;
using FloraDex.Web.Application.Interfaces;
using FloraDex.Web.Domain.Entities;
using FloraDex.Web.Infrastructure.External;
using FluentResults;
using Microsoft.EntityFrameworkCore;

namespace FloraDex.Web.Application.Services;

public class PlantService
{
    private readonly IApplicationDbContext _context;
    private readonly AiConnector _aiConnector;

    public PlantService(IApplicationDbContext context, AiConnector aiConnector)
    {
        _context = context;
        _aiConnector = aiConnector;
    }

    public async Task CreatePlantAsync(Guid userId, string name, string imageUrl)
    {
        var plant = new Plant
        {
            PlantName = name,
            ImageUrl = imageUrl,
            UserId = userId
        };

        _context.Plants.Add(plant);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Plant>> GetUserPlantsAsync(Guid userId)
    {
        return await Task.FromResult(new List<Plant>
        {
            new Plant
            {
                Id = 1,
                PlantName = "Monstera Deliciosa",
                Description = "A popular indoor plant known for its large, heart-shaped leaves with natural holes.",
                CareInstructions = "Thrives in bright, indirect sunlight. Water every 1-2 weeks.",
                ImageUrl = "https://images.unsplash.com/photo-1614594975525-e45190c55d0b",
                UserId = userId
            },
            new Plant
            {
                Id = 2,
                PlantName = "Snake Plant",
                Description = "A hardy plant with stiff, sword-like leaves. Excellent for purifying air.",
                CareInstructions = "Tolerates low light. Water only when the soil is completely dry.",
                ImageUrl = "https://images.unsplash.com/photo-1593482892290-f54927ae1b6c",
                UserId = userId
            },
            new Plant
            {
                Id = 3,
                PlantName = "Fiddle Leaf Fig",
                Description = "Known for its large, heavily veined, and violin-shaped leaves.",
                CareInstructions = "Needs consistent bright light and consistent watering schedule.",
                ImageUrl = "https://images.unsplash.com/photo-1542601906990-b4d3fb778b09",
                UserId = userId
            }
        });

        // TODO
        // return await _context.Plants
        //     .Where(p => p.UserId == userId)
        //     .ToListAsync(); 
    }

    public async Task<List<Plant>> GetAllPlantsAsync()
    {
        return plants;

        // Even though it's an interface, you can still use LINQ!
        // return await _context.Plants
        //     .Take(50)
        //     .ToListAsync(); 
            // Note: To use ToListAsync() here, you'll need the EF Core package 
            // in the Application layer, which is the "trade-off" we discussed.
    }

    public async Task<Result<AnalyzePlantResponseDto>> GetPlantInfo(byte[] imageData, string language = "en-US")
    {
        return await _aiConnector.GetPlantInfo(imageData, language);
    }

    private List<Plant> plants = new List<Plant>
        {
            new Plant
            {
                Id = 1,
                PlantName = "Monstera Deliciosa",
                Description = "A popular indoor plant known for its large, heart-shaped leaves with natural holes.",
                CareInstructions = "Thrives in bright, indirect sunlight. Water every 1-2 weeks.",
                ImageUrl = "https://images.unsplash.com/photo-1614594975525-e45190c55d0b",
                UserId = Guid.NewGuid()
            },
            new Plant
            {
                Id = 2,
                PlantName = "Snake Plant",
                Description = "A hardy plant with stiff, sword-like leaves. Excellent for purifying air.",
                CareInstructions = "Tolerates low light. Water only when the soil is completely dry.",
                ImageUrl = "https://images.unsplash.com/photo-1593482892290-f54927ae1b6c",
                UserId = Guid.NewGuid()
            },
            new Plant
            {
                Id = 3,
                PlantName = "Fiddle Leaf Fig",
                Description = "Known for its large, heavily veined, and violin-shaped leaves.",
                CareInstructions = "Needs consistent bright light and consistent watering schedule.",
                ImageUrl = "https://images.unsplash.com/photo-1542601906990-b4d3fb778b09",
                UserId = Guid.NewGuid()
            }
        };
}
