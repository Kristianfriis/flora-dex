using System;

namespace FloraDex.Web.Api.Dto;

public class UserDto
{
    public Guid Id { get; set; } = default!;
    public string ExternalId {get; set;} = default!;
    public string Email { get; set; } = default!;
    public string? Name { get; set; }
    public DateTime CreatedAt { get; set; }
}