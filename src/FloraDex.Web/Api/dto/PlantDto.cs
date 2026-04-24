using System;

namespace FloraDex.Web.Api.dto;

public class PlantDto
{
    public long Id { get; set; } = default!;
    public string? PlantName { get; set; }
    public string? Description { get; set; }
    public string? CareInstructions { get; set; }
    public string ImageUrl { get; set; } = default!;
}
