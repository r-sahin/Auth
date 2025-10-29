using Auth.Applicaton.Features.Roles.Commands;
using Auth.Applicaton.Features.Roles.Queries;
using Auth.Applicaton.Features.User.Commands;
using MediatR;

namespace Auth.API.AuthModule;

public static class RoleEndpoints
{
    public static void MapRoleEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/roles")
             .WithTags("Roles")
             .WithOpenApi()
             .RequireAuthorization();

        group.MapGet("", GetRolesAsync)
            .WithSummary("Get Roles")
            .WithDescription("Get list of all roles")
            .Produces<List<RoleListDto>>(200)
            .Produces(401)
            .Produces(403);

        group.MapGet("{id:guid}", GetRoleByIdAsync)
            .WithSummary("Get Role By ID")
            .WithDescription("Get role details by ID")
            .Produces<RoleDetailDto>(200)
            .Produces(404)
            .Produces(401)
            .Produces(403);

        group.MapPost("", CreateRoleAsync)
            .WithSummary("Create Role")
            .WithDescription("Create a new role")
            .Produces<Guid>(201)
            .Produces(400)
            .Produces(401)
            .Produces(403);

        group.MapPut("{id:guid}", UpdateRoleAsync)
            .WithSummary("Update Role")
            .WithDescription("Update role information")
            .Produces(200)
            .Produces(400)
            .Produces(404)
            .Produces(401)
            .Produces(403);

        group.MapDelete("{id:guid}", DeleteRoleAsync)
            .WithSummary("Delete Role")
            .WithDescription("Delete a role")
            .Produces(200)
            .Produces(400)
            .Produces(404)
            .Produces(401)
            .Produces(403);

        group.MapPost("{roleId:guid}/permissions/{permissionId:guid}", AssignPermissionToRoleAsync)
            .WithSummary("Assign Permission to Role")
            .WithDescription("Assign a permission to a role")
            .Produces(200)
            .Produces(400)
            .Produces(404)
            .Produces(401)
            .Produces(403);

        group.MapDelete("{roleId:guid}/permissions/{permissionId:guid}", RemovePermissionFromRoleAsync)
            .WithSummary("Remove Permission from Role")
            .WithDescription("Remove a permission from a role")
            .Produces(200)
            .Produces(404)
            .Produces(401)
            .Produces(403);
    }

    private static async Task<IResult> GetRolesAsync(IMediator mediator)
    {
        var query = new GetRolesQuery();
        var result = await mediator.Send(query);

        return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
    }

    private static async Task<IResult> GetRoleByIdAsync(Guid id, IMediator mediator)
    {
        var query = new GetRoleByIdQuery { Id = id };
        var result = await mediator.Send(query);

        return result.IsSuccess ? Results.Ok(result) : result.Message == "Role bulunamadı!" ? Results.NotFound(result) : Results.BadRequest(result);
    }

    private static async Task<IResult> CreateRoleAsync(CreateRoleCommand command, IMediator mediator)
    {
        var result = await mediator.Send(command);

        return result.IsSuccess ? Results.Created($"/api/roles/{result.Data}", result) : Results.BadRequest(result);
    }
    private static async Task<IResult> UpdateRoleAsync(Guid id, UpdateRoleCommand command, IMediator mediator)
    {
        command.Id = id;
        var result = await mediator.Send(command);
        return result.IsSuccess ? Results.Ok(result) : result.Message == "Role bulunamadı!" ? Results.NotFound(result) : Results.BadRequest(result);
    }

    private static async Task<IResult> DeleteRoleAsync(Guid id, IMediator mediator)
    {
        var command = new DeleteRoleCommand
        {
            Id = id
        };
        var result = await mediator.Send(command);
        return result.IsSuccess ? Results.Ok(result) : result.Message == "Role bulunamadı!" ? Results.NotFound(result) : Results.BadRequest(result);
    }

    private static async Task<IResult> AssignPermissionToRoleAsync(Guid roleId, Guid permissionId, IMediator mediator)
    {
        var command = new AssignPermissionToRoleCommand { PermissionId = permissionId, RoleId = roleId };
        var result = await mediator.Send(command);
        return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
    }
    private static async Task<IResult> RemovePermissionFromRoleAsync(Guid roleId, Guid permissionId, IMediator mediator)
    {
        var command = new RemovePermissionFromRoleCommand
        {
            RoleId = roleId,
            PermissionId = permissionId
        };
        var result = await mediator.Send(command);

        return result.IsSuccess
            ? Results.Ok(result)
            : Results.BadRequest(result);
    }
}
