using BackendChallenge.Api.Configuration;
using BackendChallenge.Api.Domain.Services;
using BackendChallenge.Api.HealthCheck;
using BackendChallenge.Api.Infrastructure.Clients;
using BackendChallenge.Api.Infrastructure.Parsers;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Backend Challenge API",
        Version = "v1",
        Description = "API para consulta de usuários processados em memória."
    });
});

builder.Services.Configure<PaginationOptions>(
    builder.Configuration.GetSection(PaginationOptions.SectionName));

builder.Services.AddHttpClient<ExternalDataClient>();

builder.Services.AddSingleton<InMemoryUserStore>();
builder.Services.AddSingleton<DataLoadState>();
builder.Services.AddSingleton<CsvUsersParser>();
builder.Services.AddSingleton<JsonUsersParser>();
builder.Services.AddSingleton<UserQueryService>();
builder.Services.AddHostedService<ExternalDataLoader>();

builder.Services.AddHealthChecks()
    .AddCheck<DataLoadHealthCheck>("data_load");

builder.WebHost.UseUrls("http://0.0.0.0:8080");

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

public partial class Program;