using DevOps.Microservice.Api.Contracts;
using DevOps.Microservice.Api.Security;

namespace DevOps.Microservice.Api.Endpoints;

public static class DevOpsEndpoints
{
    private static readonly string[] UnsupportedMethods =
    [
        "GET",
        "PUT",
        "PATCH",
        "DELETE",
        "OPTIONS",
        "HEAD"
    ];

    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/healthz", () => Results.Ok(new { status = "ok" }));
        return endpoints;
    }

    public static IEndpointRouteBuilder MapDevOpsEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/DevOps", HandleDevOpsRequest);
        endpoints.MapMethods("/DevOps", UnsupportedMethods, () => Results.Text("ERROR"));

        return endpoints;
    }

    private static async Task<IResult> HandleDevOpsRequest(
        DevOpsRequest request,
        HttpRequest httpRequest,
        JwtValidator jwtValidator,
        ReplayProtectionStore replayProtectionStore,
        DevOpsSecurityOptions securityOptions,
        CancellationToken cancellationToken)
    {
        var apiKey = httpRequest.Headers["X-Parse-REST-API-Key"].ToString();
        if (!CryptographicComparer.FixedTimeEquals(apiKey, securityOptions.ApiKey))
        {
            return Results.Unauthorized();
        }

        var jwt = httpRequest.Headers["X-JWT-KWY"].ToString();
        var validation = jwtValidator.Validate(jwt);
        if (!validation.IsValid)
        {
            return Results.Unauthorized();
        }

        var accepted = await replayProtectionStore.TryAcceptAsync(
            validation.JwtId,
            validation.ExpiresAt,
            cancellationToken);

        if (!accepted)
        {
            return Results.Conflict(new { detail = "JWT already used" });
        }

        return Results.Ok(new DevOpsResponse($"Hello {request.To} your message will be sent"));
    }
}
