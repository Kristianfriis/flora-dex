using System;
using FloraDex.Web.Api.Dto;
using FloraDex.Web.Domain.Entities;

namespace FloraDex.Web.Api.Mappers;

public static class UserMappers
{
    public static UserDto ToDto(this User user)
    {
        return new UserDto()
        {
            Id = user.Id,
            ExternalId = user.ExternalId,
            Name = user.Name,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        };
    }

    public static User ToDomain(this UserDto dto)
    {
          return new User()
        {
            Id = dto.Id,
            ExternalId = dto.ExternalId,
            Name = dto.Name,
            Email = dto.Email,
            CreatedAt = dto.CreatedAt
        };
    }
}
