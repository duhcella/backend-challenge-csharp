using BackendChallenge.Api.Configuration;
using BackendChallenge.Api.Contracts.Requests;
using BackendChallenge.Api.Contracts.Responses;
using Microsoft.Extensions.Options;

namespace BackendChallenge.Api.Domain.Services;

public sealed class UserQueryService
{
    private static readonly HashSet<string> ValidRegions =
    [
        "norte",
        "nordeste",
        "centro-oeste",
        "sudeste",
        "sul"
    ];

    private static readonly HashSet<string> ValidTypes =
    [
        "special",
        "normal",
        "laborious"
    ];

    private readonly InMemoryUserStore _store;
    private readonly PaginationOptions _paginationOptions;

    public UserQueryService(
        InMemoryUserStore store,
        IOptions<PaginationOptions> paginationOptions)
    {
        _store = store;
        _paginationOptions = paginationOptions.Value;
    }

    public GetUsersResponse Query(UserQueryRequest request)
    {
        Validate(request);

        IEnumerable<ProcessedUserResponse> query = _store.GetAll();

        if (!string.IsNullOrWhiteSpace(request.Region))
        {
            var normalizedRegion = request.Region.Trim();

            query = query.Where(x =>
                string.Equals(
                    x.Location.Region,
                    normalizedRegion,
                    StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(request.Type))
        {
            var normalizedType = request.Type.Trim();

            query = query.Where(x =>
                string.Equals(
                    x.Type,
                    normalizedType,
                    StringComparison.OrdinalIgnoreCase));
        }

        query = query
            .OrderBy(x => x.Email, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.Name.First, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.Name.Last, StringComparer.OrdinalIgnoreCase);

        var totalCount = query.Count();

        var users = query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        return new GetUsersResponse
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            Users = users
        };
    }

    private void Validate(UserQueryRequest request)
    {
        if (request.PageNumber < 1)
        {
            throw new ArgumentException("pageNumber deve ser maior ou igual a 1.");
        }

        if (request.PageSize < 1)
        {
            throw new ArgumentException("pageSize deve ser maior ou igual a 1.");
        }

        if (request.PageSize > _paginationOptions.MaxPageSize)
        {
            throw new ArgumentException(
                $"pageSize deve ser menor ou igual a {_paginationOptions.MaxPageSize}.");
        }

        if (!string.IsNullOrWhiteSpace(request.Region))
        {
            var normalizedRegion = request.Region.Trim().ToLowerInvariant();

            if (!ValidRegions.Contains(normalizedRegion))
            {
                throw new ArgumentException("region inválida.");
            }
        }

        if (!string.IsNullOrWhiteSpace(request.Type))
        {
            var normalizedType = request.Type.Trim().ToLowerInvariant();

            if (!ValidTypes.Contains(normalizedType))
            {
                throw new ArgumentException("type inválido.");
            }
        }
    }
}