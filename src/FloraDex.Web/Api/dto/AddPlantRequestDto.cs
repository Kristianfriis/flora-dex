using System;

namespace FloraDex.Web.Api.dto;

public class AddPlantRequestDto
{
    public string? PlantName { get; set; }
    public string? Description { get; set; }
    public string? CareInstructions { get; set; }
    public IFormFile? Image { get; set; }
    public Guid UserId { get; set; } = default!;
}
