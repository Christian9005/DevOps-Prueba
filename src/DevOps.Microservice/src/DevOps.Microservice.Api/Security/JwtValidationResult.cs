namespace DevOps.Microservice.Api.Security;

public sealed record JwtValidationResult(
    bool IsValid,
    string JwtId,
    DateTimeOffset ExpiresAt)
{
    public static JwtValidationResult Invalid { get; } = new(false, string.Empty, DateTimeOffset.MinValue);
}
