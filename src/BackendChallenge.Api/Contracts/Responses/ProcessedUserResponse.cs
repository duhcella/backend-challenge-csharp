namespace BackendChallenge.Api.Contracts.Responses;

public sealed class ProcessedUserResponse
{
    public string Type { get; init; } = string.Empty;
    public string Gender { get; init; } = string.Empty;
    public NameResponse Name { get; init; } = new();
    public LocationResponse Location { get; init; } = new();
    public string Email { get; init; } = string.Empty;
    public DateTime Birthday { get; init; }
    public DateTime Registered { get; init; }
    public IReadOnlyCollection<string> TelephoneNumbers { get; init; } = [];
    public IReadOnlyCollection<string> MobileNumbers { get; init; } = [];
    public PictureResponse Picture { get; init; } = new();
    public string Nationality { get; init; } = string.Empty;
}

public sealed class NameResponse
{
    public string Title { get; init; } = string.Empty;
    public string First { get; init; } = string.Empty;
    public string Last { get; init; } = string.Empty;
}

public sealed class LocationResponse
{
    public string Region { get; init; } = string.Empty;

    /// <summary>
    /// Exemplo: "123 Rua X"
    /// </summary>
    public string Street { get; init; } = string.Empty;

    public string City { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;

    /// <summary>
    /// Mantido como string para evitar perda de informação (ex: zeros à esquerda)
    /// </summary>
    public string Postcode { get; init; } = string.Empty;

    public CoordinatesResponse Coordinates { get; init; } = new();
    public TimezoneResponse Timezone { get; init; } = new();
}

public sealed class CoordinatesResponse
{
    public string Latitude { get; init; } = string.Empty;
    public string Longitude { get; init; } = string.Empty;
}

public sealed class TimezoneResponse
{
    public string Offset { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}

public sealed class PictureResponse
{
    public string Large { get; init; } = string.Empty;
    public string Medium { get; init; } = string.Empty;
    public string Thumbnail { get; init; } = string.Empty;
}