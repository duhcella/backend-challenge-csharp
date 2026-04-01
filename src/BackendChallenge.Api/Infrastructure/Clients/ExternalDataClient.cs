namespace BackendChallenge.Api.Infrastructure.Clients;

public sealed class ExternalDataClient
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public ExternalDataClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<string> GetCsvAsync(CancellationToken cancellationToken)
    {
        var url = _configuration["ExternalSources:CsvUrl"]
                  ?? throw new InvalidOperationException("CSV URL não configurada.");

        return await _httpClient.GetStringAsync(url, cancellationToken);
    }

    public async Task<string> GetJsonAsync(CancellationToken cancellationToken)
    {
        var url = _configuration["ExternalSources:JsonUrl"]
                  ?? throw new InvalidOperationException("JSON URL não configurada.");

        return await _httpClient.GetStringAsync(url, cancellationToken);
    }
}
