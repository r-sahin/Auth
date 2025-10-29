using Auth.Applicaton.Features.Permission.Queries;
using Auth.Applicaton.Features.User.Queries;
using MediatR;

namespace Auth.API.AuthModule;

public static class PermissionEndpoints
{
    public static void MapPermissionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/permissions")
            .WithTags("Permissions")
            .WithOpenApi()
            .RequireAuthorization();

        group.MapGet("", GetPermissionsAsync)
            .WithSummary("Get Permissions")
            .WithDescription("Get list of all permissions")
            .Produces<List<PermissionDto>>(200)
            .Produces(401)
            .Produces(403);

        group.MapGet("categories", GetPermissionCategoriesAsync)
            .WithSummary("Get Permission Categories")
            .WithDescription("Get list of permission categories")
            .Produces<List<string>>(200)
            .Produces(401)
            .Produces(403);

        group.MapGet("{id:guid}", GetPermissionByIdAsync)
            .WithSummary("Get Permission By ID")
            .WithDescription("Get permission details by ID")
            .Produces<PermissionDto>(200)
            .Produces(404)
            .Produces(401)
            .Produces(403);
    }

    private static async Task<IResult> GetPermissionsAsync(
        IMediator mediator)
    {
        var query = new GetPermissionsQuery();
        var result = await mediator.Send(query);

        return result.IsSuccess
            ? Results.Ok(result)
            : Results.BadRequest(result);
    }

    private static async Task<IResult> GetPermissionCategoriesAsync(
        IMediator mediator)
    {
        var query = new GetPermissionCategoriesQuery();
        var result = await mediator.Send(query);

        return result.IsSuccess
            ? Results.Ok(result)
            : Results.BadRequest(result);
    }

    private static async Task<IResult> GetPermissionByIdAsync(
        Guid id,
        IMediator mediator)
    {
        var query = new GetPermissionByIdQuery { Id = id };
        var result = await mediator.Send(query);

        return result.IsSuccess
            ? Results.Ok(result)
            : result.Message == "Permission not found"
                ? Results.NotFound(result)
                : Results.BadRequest(result);
    }
}
