using FloraDex.Web.Api.Dto;
using FloraDex.Web.Api.Mappers;
using FloraDex.Web.Application.Interfaces;
using FloraDex.Web.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FloraDex.Web.Api.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/user").WithTags("User");

        // GET: All Users
        group.MapGet("/", async (IApplicationDbContext db) =>
        {
            var users = await db.Users.ToListAsync();
            return Results.Ok(users.Select(u => u.ToDto()));
        })
        .WithName("GetUsers")
        .Produces<List<UserDto>>();

        // GET: By ID (Primary Key)
        group.MapGet("/{id}", async (string id, IApplicationDbContext db) =>
        {
            var user = await db.Users.FindAsync(id);

            return user is not null 
                ? Results.Ok(user.ToDto()) 
                : Results.NotFound();
        })
        .WithName("GetUser")
        .Produces<UserDto>()
        .Produces(StatusCodes.Status404NotFound);

        // GET: By External ID
        group.MapGet("/externalid/{id}", async (string id, IApplicationDbContext db) =>
        {
            // Use SingleOrDefaultAsync so it returns null instead of throwing an exception
            var user = await db.Users.SingleOrDefaultAsync(x => x.ExternalId == id);

            if (user is null)
                return Results.NotFound();

            return Results.Ok(user.ToDto());
        })
        .WithName("GetUserByExternalId")
        .Produces<UserDto>()
        .Produces(StatusCodes.Status404NotFound);

        // POST: Create User
        group.MapPost("/", async ([FromBody] UserDto userDto, IApplicationDbContext db) =>
        {
            // You might need a ToEntity() mapper or manual assignment
            var user = userDto.ToDomain();

            db.Users.Add(user);
            await db.SaveChangesAsync();

            return Results.Created($"/user/{user.Id}", user.ToDto());
        })
        .WithName("CreateUser")
        .Produces<UserDto>(StatusCodes.Status201Created);

        // PUT: Update User
        group.MapPut("/{id}", async (string id, [FromBody] UserDto userDto, IApplicationDbContext db) =>
        {
            var user = await db.Users.FindAsync(id);

            if (user is null)
                return Results.NotFound();

            // Update properties
            user.Name = userDto.Name;
            user.Email = userDto.Email;

            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .WithName("UpdateUser")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound);
    }
}