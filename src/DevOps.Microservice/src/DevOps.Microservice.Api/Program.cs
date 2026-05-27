using DevOps.Microservice.Api.Endpoints;
using DevOps.Microservice.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDevOpsApplicationServices(builder.Configuration);

var app = builder.Build();

app.UseHttpsRedirection();

app.MapHealthEndpoints();
app.MapDevOpsEndpoints();

await app.RunAsync();

public partial class Program
{
    protected Program()
    {
    }
}
