using System;

namespace FloraDex.Web.Domain.Entities;

public class Plant
{
    public long Id { get; set; } = default!;
    public string? PlantName { get; set; }
    public string? Description { get; set; }
    public string? CareInstructions { get; set; }
    public string ImageUrl { get; set; } = default!;

    // Foreign Key and Navigation Property
    public Guid UserId { get; set; } = default!;
    public User User { get; set; } = default!;
}
