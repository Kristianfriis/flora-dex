using System;

namespace FloraDex.Web.Api.dto;

public class PlantLookupDto
{
    public long Id { get; set; } = default!;
    public string? PlantName { get; set; }
}
