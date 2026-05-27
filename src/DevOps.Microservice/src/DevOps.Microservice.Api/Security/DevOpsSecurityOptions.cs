namespace DevOps.Microservice.Api.Security;

public sealed record DevOpsSecurityOptions(
    string ApiKey,
    string JwtSecret);
