using BackendChallenge.Api.Domain.Services;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace BackendChallenge.Api.HealthCheck;

public sealed class DataLoadHealthCheck : IHealthCheck
{
    private readonly DataLoadState _dataLoadState;

    public DataLoadHealthCheck(DataLoadState dataLoadState)
    {
        _dataLoadState = dataLoadState;
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        if (_dataLoadState.HasError)
        {
            return Task.FromResult(
                HealthCheckResult.Unhealthy(
                    description: $"Falha ao carregar os dados: {_dataLoadState.ErrorMessage}"));
        }

        if (!_dataLoadState.IsLoaded)
        {
            return Task.FromResult(
                HealthCheckResult.Degraded("Os dados ainda estão sendo carregados."));
        }

        return Task.FromResult(
            HealthCheckResult.Healthy("Os dados foram carregados com sucesso."));
    }
}

