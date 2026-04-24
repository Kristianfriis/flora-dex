using System;

namespace FloraDex.Web.dto;

public class AnalyzePlantResponseDto
{
    public string? PlantName { get; set; }
    public string? Description { get; set; }
    public string? CareInstructions { get; set; }
    public bool IsAPlant { get; set; }
}
