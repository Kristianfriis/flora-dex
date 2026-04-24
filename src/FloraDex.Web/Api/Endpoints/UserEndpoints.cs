using System;
using FloraDex.Web.Api.Dto;
using Microsoft.AspNetCore.Mvc;

namespace FloraDex.Web.Api.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/user").WithTags("User");

        group.MapGet("/", () => Results.Ok(new { Message = "User endpoint is working!" }))
            .WithName("GetUsers")
            .WithSummary("Retrieves a list of users.")
            .WithDescription("This endpoint returns a list of all users in the system.")
            .Produces<List<User>>();

        group.MapGet("/{id}", (int id) => Results.Ok(new { Message = $"User with ID {id} not found." }))
            .WithName("GetUser")
            .WithSummary("Retrieves details for a specific user.")
            .WithDescription("This endpoint returns details for a user with the specified ID.")
            .Produces<User>();

        group.MapGet("/externalid/{id}", (string id) => Results.Ok(new { Message = $"User with external ID {id} not found." }))
            .WithName("GetUserByExternalId")
            .WithSummary("Retrieves details for a specific user by external ID.")
            .WithDescription("This endpoint returns details for a user with the specified external ID.")
            .Produces<User>();

        group.MapPost("/", ([FromBody] User user) => Results.Ok())
            .WithName("CreateUser")
            .WithSummary("Creates a new user.")
            .WithDescription("This endpoint allows you to create a new user in the system.");

        group.MapPut("/", ([FromBody] User user) => Results.Ok())
            .WithName("UpdateUser")
            .WithSummary("Updates an existing user.")
            .WithDescription("This endpoint allows you to update an existing user's information.");
    }
}
