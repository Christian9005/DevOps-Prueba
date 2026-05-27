namespace DevOps.Microservice.Api.Contracts;

public sealed record DevOpsRequest(
    string Message,
    string To,
    string From,
    int TimeToLifeSec);
