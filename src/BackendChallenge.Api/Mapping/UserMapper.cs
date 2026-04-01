using BackendChallenge.Api.Contracts.Responses;
using BackendChallenge.Api.Domain.Models.Raw;
using BackendChallenge.Api.Domain.Utils;

namespace BackendChallenge.Api.Mapping;

public static class UserMapper
{
    public static ProcessedUserResponse Map(RawUser source)
    {
        return new ProcessedUserResponse
        {
            Type = UserTypeResolver.Resolve(
                source.Location?.Coordinates?.Latitude ?? string.Empty,
                source.Location?.Coordinates?.Longitude ?? string.Empty),
            Gender = GenderNormalizer.Normalize(source.Gender) ?? string.Empty,
            Name = new NameResponse
            {
                Title = source.Name?.Title ?? string.Empty,
                First = source.Name?.First ?? string.Empty,
                Last = source.Name?.Last ?? string.Empty
            },
            Location = new LocationResponse
            {
                Region = RegionResolver.Resolve(source.Location?.State),
                Street = FormatStreet(source.Location?.Street),
                City = source.Location?.City ?? string.Empty,
                State = source.Location?.State ?? string.Empty,
                Postcode = FormatPostcode(source.Location?.Postcode),
                Coordinates = new CoordinatesResponse
                {
                    Latitude = source.Location?.Coordinates?.Latitude ?? string.Empty,
                    Longitude = source.Location?.Coordinates?.Longitude ?? string.Empty
                },
                Timezone = new TimezoneResponse
                {
                    Offset = source.Location?.Timezone?.Offset ?? string.Empty,
                    Description = source.Location?.Timezone?.Description ?? string.Empty
                }
            },
            Email = source.Email ?? string.Empty,
            Birthday = source.Dob?.Date ?? DateTime.MinValue,
            Registered = source.Registered?.Date ?? DateTime.MinValue,
            TelephoneNumbers = NormalizePhones(source.Phone),
            MobileNumbers = NormalizePhones(source.Cell),
            Picture = new PictureResponse
            {
                Large = source.Picture?.Large ?? string.Empty,
                Medium = source.Picture?.Medium ?? string.Empty,
                Thumbnail = source.Picture?.Thumbnail ?? string.Empty
            },
            Nationality = "BR"
        };
    }

    private static IReadOnlyCollection<string> NormalizePhones(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return [];

        var normalized = PhoneNormalizer.ToE164(phone);

        if (string.IsNullOrWhiteSpace(normalized))
            return [];

        return [normalized];
    }

    private static string FormatStreet(RawStreet? street)
    {
        if (street is null)
            return string.Empty;

        var name = (street.Name ?? string.Empty).Trim();
        var number = (street.Number ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(number))
            return string.Empty;

        if (string.IsNullOrWhiteSpace(name))
            return number;

        if (string.IsNullOrWhiteSpace(number))
            return name;

        return $"{number} {name}";
    }

    private static string FormatPostcode(object? postcode)
    {
        if (postcode is null)
            return string.Empty;

        return postcode switch
        {
            string text => text.Trim(),
            int number => number.ToString(),
            long number => number.ToString(),
            _ => postcode.ToString()?.Trim() ?? string.Empty
        };
    }
}