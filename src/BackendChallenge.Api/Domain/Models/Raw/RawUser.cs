namespace BackendChallenge.Api.Domain.Models.Raw;

public sealed class RawUser
{
    public string? Gender { get; init; }
    public RawName Name { get; init; } = new();
    public RawLocation Location { get; init; } = new();
    public string Email { get; init; } = string.Empty;
    public RawDateValue Dob { get; init; } = new();
    public RawDateValue Registered { get; init; } = new();
    public string? Phone { get; init; }
    public string? Cell { get; init; }
    public RawPicture Picture { get; init; } = new();
}

public sealed class RawName
{
    public string Title { get; init; } = string.Empty;
    public string First { get; init; } = string.Empty;
    public string Last { get; init; } = string.Empty;
}

public sealed class RawLocation
{
    public RawStreet Street { get; init; } = new();
    public string City { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public int Postcode { get; init; }
    public RawCoordinates Coordinates { get; init; } = new();
    public RawTimezone Timezone { get; init; } = new();
}

public sealed class RawStreet
{
    public string Number { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
}

public sealed class RawCoordinates
{
    public string Latitude { get; init; } = string.Empty;
    public string Longitude { get; init; } = string.Empty;
}

public sealed class RawTimezone
{
    public string Offset { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}

public sealed class RawDateValue
{
    public DateTime Date { get; init; }
}

public sealed class RawPicture
{
    public string Large { get; init; } = string.Empty;
    public string Medium { get; init; } = string.Empty;
    public string Thumbnail { get; init; } = string.Empty;
}
