using System;

namespace FloraDex.Web.Infrastructure.External;

public class AiImageEntity
{
    public string? CommonName { get; set; }
    public string? ScientificName { get; set; }
    public string? Description { get; set; }
    public string? ImmediateCareInstructions { get; set; }
    public string? CareInstructions { get; set; }
    public bool IsAPlant { get; set; }
}
