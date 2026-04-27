using System;
using FloraDex.Web.Api.dto;
using FloraDex.Web.Domain.Entities;

namespace FloraDex.Web.Api.Mappers;

public static class PlantMappers
{
    public static PlantDto ToDto(this Plant plant)
    {
        return new PlantDto
        {
            Id = plant.Id,
            PlantName = plant.PlantName,
            Description = plant.Description,
            CareInstructions = plant.CareInstructions,
            ImageUrl = plant.ImageUrl
        };
    }

    public static PlantLookupDto ToLookupDto(this Plant plant)
    {
        return new PlantLookupDto
        {
            Id = plant.Id,
            PlantName = plant.PlantName
        };
    }

    public static Plant ToDomain(this PlantDto plantDto)
    {
        return new Plant
        {
            Id = plantDto.Id,
            PlantName = plantDto.PlantName,
            Description = plantDto.Description,
            CareInstructions = plantDto.CareInstructions,
            ImageUrl = plantDto.ImageUrl
        };
    }
}
