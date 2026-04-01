using System.Text.Json;
using System.Text.Json.Serialization;
using BackendChallenge.Api.Domain.Models.Raw;

namespace BackendChallenge.Api.Infrastructure.Parsers;

public sealed class JsonUsersParser
{
    public IReadOnlyCollection<RawUser> Parse(string json)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var wrapper = JsonSerializer.Deserialize<JsonWrapper>(json, options);

        if (wrapper?.Results is null)
            return [];

        return wrapper.Results.Select(Map).ToList();
    }

    private static RawUser Map(JsonUserSource source)
    {
        return new RawUser
        {
            Gender = source.Gender,
            Name = new RawName
            {
                Title = source.Name?.Title ?? string.Empty,
                First = source.Name?.First ?? string.Empty,
                Last = source.Name?.Last ?? string.Empty
            },
            Location = new RawLocation
            {
                Street = new RawStreet
                {
                    Number = source.Location?.Street ?? string.Empty,
                    Name = string.Empty
                },
                City = source.Location?.City ?? string.Empty,
                State = source.Location?.State ?? string.Empty,
                Postcode = TryConvertToInt(source.Location?.Postcode),
                Coordinates = new RawCoordinates
                {
                    Latitude = source.Location?.Coordinates?.Latitude ?? string.Empty,
                    Longitude = source.Location?.Coordinates?.Longitude ?? string.Empty
                },
                Timezone = new RawTimezone
                {
                    Offset = source.Location?.Timezone?.Offset ?? string.Empty,
                    Description = source.Location?.Timezone?.Description ?? string.Empty
                }
            },
            Email = source.Email ?? string.Empty,
            Dob = new RawDateValue { Date = source.Dob?.Date ?? DateTime.MinValue },
            Registered = new RawDateValue { Date = source.Registered?.Date ?? DateTime.MinValue },
            Phone = source.Phone,
            Cell = source.Cell,
            Picture = new RawPicture
            {
                Large = source.Picture?.Large ?? string.Empty,
                Medium = source.Picture?.Medium ?? string.Empty,
                Thumbnail = source.Picture?.Thumbnail ?? string.Empty
            }
        };
    }

    private static int TryConvertToInt(object? value)
    {
        if (value is null)
            return 0;

        return int.TryParse(value.ToString(), out var parsed) ? parsed : 0;
    }

    private sealed class JsonWrapper
    {
        [JsonPropertyName("results")]
        public List<JsonUserSource>? Results { get; set; }
    }
    // =======================
    // JSON MODELS (INTERNAL)
    // =======================
    private sealed class JsonUserSource
    {
        public string? Gender { get; set; }
        public JsonName? Name { get; set; }
        public JsonLocation? Location { get; set; }
        public string? Email { get; set; }
        public JsonDateValue? Dob { get; set; }
        public JsonDateValue? Registered { get; set; }
        public string? Phone { get; set; }
        public string? Cell { get; set; }
        public JsonPicture? Picture { get; set; }
    }

    private sealed class JsonName
    {
        public string? Title { get; set; }
        public string? First { get; set; }
        public string? Last { get; set; }
    }

    private sealed class JsonLocation
    {
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public object? Postcode { get; set; }
        public JsonCoordinates? Coordinates { get; set; }
        public JsonTimezone? Timezone { get; set; }
    }

    private sealed class JsonCoordinates
    {
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
    }

    private sealed class JsonTimezone
    {
        public string? Offset { get; set; }
        public string? Description { get; set; }
    }

    private sealed class JsonDateValue
    {
        public DateTime Date { get; set; }
    }

    private sealed class JsonPicture
    {
        public string? Large { get; set; }
        public string? Medium { get; set; }
        public string? Thumbnail { get; set; }
    }
}
