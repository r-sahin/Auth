using Auth.Applicaton.Features.User.Commands;
using MediatR;

namespace Auth.API.AuthModule;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/auth").WithTags("Authenticaiton").WithOpenApi();

        group.MapPost("login", LoginAsync)
            .WithSummary("User Login")
            .WithDescription("Kullanıcı girişi ve geriye token döner")
            .Produces<LoginResponse>(200)
            .Produces(400)
            .Produces(401);

        group.MapPost("refresh", RefreshTokenAsync)
            .WithSummary("Refresh Token")
            .WithDescription("Refrest Token using...")
            .Produces<LoginResponse>(200)
            .Produces(400)
            .Produces(401);

        group.MapPost("logout", LogoutAsync)
            .RequireAuthorization()
            .WithSummary("User Logout")
            .WithDescription("Kullanıcı çıkış yaptı ve token geçersiz hale geldi")
            .Produces(200);
    }

    private static async Task<IResult> LoginAsync(LoginCommand command, IMediator mediator)
    {
        var result = await mediator.Send(command);
        return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
    }

    private static async Task<IResult> RefreshTokenAsync(RefreshTokenCommand command, IMediator mediator)
    {
        var result = await mediator.Send(command);
        return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
    }

    private static async Task<IResult> LogoutAsync(IMediator mediator, LogoutCommand command)
    {
        var result = await mediator.Send(command);
        return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
    }


}
