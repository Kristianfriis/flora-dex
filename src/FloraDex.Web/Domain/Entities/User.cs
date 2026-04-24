using System;

namespace FloraDex.Web.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = default!;
    public string ExternalId {get; set;} = default!;
    public string Email { get; set; } = default!;
    public string? Name { get; set; }
    public DateTime CreatedAt { get; set; }

    // One User -> Many Plants
    public ICollection<Plant> Plants { get; set; } = new List<Plant>();
}
