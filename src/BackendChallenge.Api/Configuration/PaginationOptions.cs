
namespace BackendChallenge.Api.Configuration;

public sealed class PaginationOptions
{
    public const string SectionName = "Pagination";

    public int DefaultPageSize { get; init; } = 10;
    public int MaxPageSize { get; init; } = 100;
}