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
        // Even though it's an interface, you can still use LINQ!
        return await _context.Plants
            .Where(p => p.UserId == userId)
            .ToListAsync(); 
            // Note: To use ToListAsync() here, you'll need the EF Core package 
            // in the Application layer, which is the "trade-off" we discussed.
    }

    public async Task<List<Plant>> GetAllPlantsAsync()
    {
        // Even though it's an interface, you can still use LINQ!
        return await _context.Plants
            .Take(50)
            .ToListAsync(); 
            // Note: To use ToListAsync() here, you'll need the EF Core package 
            // in the Application layer, which is the "trade-off" we discussed.
    }

    public async Task<Result<AnalyzePlantResponseDto>> GetPlantInfo(byte[] imageData, string language = "en-US")
    {
        return await _aiConnector.GetPlantInfo(imageData, language);
    }
}
