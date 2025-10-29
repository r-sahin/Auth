using Auth.Applicaton.Features.User.Commands;
using Auth.Applicaton.Features.User.Queries;
using Auth.Domain.Entities.User;
using MediatR;

namespace Auth.API.AuthModule;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/users")
           .WithTags("Users")
           .WithOpenApi()
           .RequireAuthorization();

        group.MapGet("", GetUserAsync)
            .WithSummary("Get Users")
            .WithDescription("Kullanıcıların listesi")
            .Produces<List<UserListDto>>(200)
            .Produces(401)
            .Produces(403);

        group.MapGet("{id:guid}", GetUserByIdAsync)
           .WithSummary("Get User By ID")
           .WithDescription("Get user details by ID")
           .Produces<UserDetailDto>(200)
           .Produces(404)
           .Produces(401)
           .Produces(403);

        group.MapPost("", CreateUserAsync)
            .WithSummary("Create User")
            .WithDescription("Create a new user")
            .Produces<Guid>(201)
            .Produces(400)
            .Produces(401)
            .Produces(403);

        group.MapPut("{id:guid}", UpdateUserAsync)
            .WithSummary("Update User")
            .WithDescription("Update user information")
            .Produces(200)
            .Produces(400)
            .Produces(404)
            .Produces(401)
            .Produces(403);

        group.MapDelete("{id:guid}", DeleteUserAsync)
            .WithSummary("Delete User")
            .WithDescription("Delete a user")
            .Produces(200)
            .Produces(404)
            .Produces(401)
            .Produces(403);

        group.MapPost("{userId:guid}/permissions/{permissionId:guid}", AssignPermissionAsync)
            .WithSummary("Assign Permission to User")
            .WithDescription("Assign a permission directly to a user")
            .Produces(200)
            .Produces(400)
            .Produces(404)
            .Produces(401)
            .Produces(403);

        group.MapDelete("{userId:guid}/permissions/{permissionId:guid}", RemovePermissionAsync)
            .WithSummary("Remove Permission from User")
            .WithDescription("Remove a permission from a user")
            .Produces(200)
            .Produces(404)
            .Produces(401)
            .Produces(403);

        group.MapPost("{userId:guid}/roles/{roleId:guid}", AssignRoleAsync)
            .WithSummary("Assign Role to User")
            .WithDescription("Assign a role to a user")
            .Produces(200)
            .Produces(400)
            .Produces(404)
            .Produces(401)
            .Produces(403);

        group.MapDelete("{userId:guid}/roles/{roleId:guid}", RemoveRoleAsync)
            .WithSummary("Remove Role from User")
            .WithDescription("Remove a role from a user")
            .Produces(200)
            .Produces(404)
            .Produces(401)
            .Produces(403);
    }

    private static async Task<IResult> GetUserAsync([AsParameters] GetUsersQuery query, IMediator mediator)
    {
        var result = await mediator.Send(query);
        return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
    }

    private static async Task<IResult> GetUserByIdAsync(Guid id, IMediator mediator)
    {
        var query = new GetUserByIdQuery { Id = id };
        var result = await mediator.Send(query);

        return result.IsSuccess ? Results.Ok(result) : result.Message == "Kullanıcı bulunamadı!" ? Results.NotFound(result) : Results.BadRequest(result);
    }

    private static async Task<IResult> CreateUserAsync(CreateUserCommand command, IMediator mediator)
    {
        var result = await mediator.Send(command);
        return result.IsSuccess ? Results.Created($"/api/users/{result.Data}", result) : Results.BadRequest(result);
    }

    private static async Task<IResult> UpdateUserAsync(Guid id, UpdateUserCommand command, IMediator mediator)
    {
        command.Id = id;
        var result = await mediator.Send(command);
        return result.IsSuccess ? Results.Ok(result) : result.Message == "Kullanıcı bulunamadı!" ? Results.NotFound(result) : Results.BadRequest(result);
    }

    private static async Task<IResult> DeleteUserAsync(Guid id, IMediator mediator)
    {
        var command = new DeleteUserCommand { Id = id };
        var result = await mediator.Send(command);
        return result.IsSuccess ? Results.Ok(result) : result.Message == "Kullanıcı bulunamadı!" ? Results.NotFound(result) : Results.BadRequest(result);
    }

    private static async Task<IResult> AssignPermissionAsync(Guid userId, Guid permissionId, IMediator mediator)
    {
        var command = new AssignPermissionCommand
        {
            UserId = userId,
            PermissionId = permissionId
        };
        var result = await mediator.Send(command);
        return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
    }

    private static async Task<IResult> RemovePermissionAsync(Guid userId, Guid permissionId, IMediator mediator)
    {
        var command = new RemovePermissionCommand
        {
            UserId = userId,
            PermissionId = permissionId
        };
        var result = await mediator.Send(command);

        return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
    }

    private static async Task<IResult> AssignRoleAsync(Guid userId, Guid roleId, IMediator mediator)
    {
        var command = new AssignRoleCommand
        {
            RoleId = roleId,
            UserId = userId
        };

        var result = await mediator.Send(command);

        return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);

    }

    private static async Task<IResult> RemoveRoleAsync(Guid userId, Guid roleId, IMediator mediator)
    {
        var command = new RemoveRoleCommand
        {
            UserId = userId,
            RoleId = roleId
        };
        var result = await mediator.Send(command);

        return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
    }

}
