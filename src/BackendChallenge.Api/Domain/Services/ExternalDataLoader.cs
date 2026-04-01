using BackendChallenge.Api.Infrastructure.Clients;
using BackendChallenge.Api.Infrastructure.Parsers;
using BackendChallenge.Api.Mapping;

namespace BackendChallenge.Api.Domain.Services;

public sealed class ExternalDataLoader : IHostedService
{
    private readonly ExternalDataClient _client;
    private readonly CsvUsersParser _csvUsersParser;
    private readonly JsonUsersParser _jsonUsersParser;
    private readonly InMemoryUserStore _store;
    private readonly DataLoadState _dataLoadState;
    private readonly ILogger<ExternalDataLoader> _logger;

    public ExternalDataLoader(
        ExternalDataClient client,
        CsvUsersParser csvUsersParser,
        JsonUsersParser jsonUsersParser,
        InMemoryUserStore store,
        DataLoadState dataLoadState,
        ILogger<ExternalDataLoader> logger)
    {
        _client = client;
        _csvUsersParser = csvUsersParser;
        _jsonUsersParser = jsonUsersParser;
        _store = store;
        _dataLoadState = dataLoadState;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Iniciando carga dos dados externos.");

            var csvContent = await _client.GetCsvAsync(cancellationToken);
            var jsonContent = await _client.GetJsonAsync(cancellationToken);

            var csvUsers = _csvUsersParser.Parse(csvContent);
            var jsonUsers = _jsonUsersParser.Parse(jsonContent);

            var users = csvUsers
                .Concat(jsonUsers)
                .Select(UserMapper.Map)
                .ToList();

            _store.SetUsers(users);
            _dataLoadState.MarkAsLoaded();

            _logger.LogInformation("Carga concluída com {Count} usuários em memória.", users.Count);
        }
        catch (Exception ex)
        {
            _dataLoadState.MarkAsFailed(ex.Message);
            _logger.LogError(ex, "Erro ao carregar os dados externos.");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}