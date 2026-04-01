using System.Globalization;
using BackendChallenge.Api.Domain.Models.Raw;
using CsvHelper;
using CsvHelper.Configuration;

namespace BackendChallenge.Api.Infrastructure.Parsers;

public sealed class CsvUsersParser
{
    public IReadOnlyCollection<RawUser> Parse(string csvContent)
    {
        using var reader = new StringReader(csvContent);
        var configuration = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HeaderValidated = null,
            MissingFieldFound = null,
            BadDataFound = null
        };

        using var csv = new CsvReader(reader, configuration);
        using var dr = new CsvDataReader(csv);

        var records = new List<RawUser>();
        while (dr.Read())
        {
            records.Add(Map(dr));
        }

        return records;
    }

    private static RawUser Map(System.Data.IDataRecord record)
    {
        return new RawUser
        {
            Gender = GetString(record, "gender"),
            Name = new RawName
            {
                Title = GetString(record, "name.title", "name__title"),
                First = GetString(record, "name.first", "name__first"),
                Last = GetString(record, "name.last", "name__last")
            },
            Location = new RawLocation
            {
                Street = new RawStreet
                {
                    Number = GetString(record, "location.street", "location.street.number", "location__street", "location__street__number"),
                    Name = GetString(record, "location.street.name", "location__street__name")
                },
                City = GetString(record, "location.city", "location__city"),
                State = GetString(record, "location.state", "location__state"),
                Postcode = TryParseInt(GetString(record, "location.postcode", "location__postcode")),
                Coordinates = new RawCoordinates
                {
                    Latitude = GetString(record, "location.coordinates.latitude", "location__coordinates__latitude"),
                    Longitude = GetString(record, "location.coordinates.longitude", "location__coordinates__longitude")
                },
                Timezone = new RawTimezone
                {
                    Offset = GetString(record, "location.timezone.offset", "location__timezone__offset"),
                    Description = GetString(record, "location.timezone.description", "location__timezone__description")
                }
            },
            Email = GetString(record, "email"),
            Dob = new RawDateValue
            {
                Date = TryParseDate(GetString(record, "dob.date", "dob__date"))
            },
            Registered = new RawDateValue
            {
                Date = TryParseDate(GetString(record, "registered.date", "registered__date"))
            },
            Phone = GetString(record, "phone"),
            Cell = GetString(record, "cell"),
            Picture = new RawPicture
            {
                Large = GetString(record, "picture.large", "picture__large"),
                Medium = GetString(record, "picture.medium", "picture__medium"),
                Thumbnail = GetString(record, "picture.thumbnail", "picture__thumbnail")
            }
        };
    }

    private static string GetString(System.Data.IDataRecord record, params string[] candidateColumns)
    {
        foreach (var columnName in candidateColumns)
        {
            for (var index = 0; index < record.FieldCount; index++)
            {
                if (!string.Equals(record.GetName(index), columnName, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (record.IsDBNull(index))
                    return string.Empty;

                return record.GetValue(index)?.ToString() ?? string.Empty;
            }
        }

        return string.Empty;
    }

    private static int TryParseInt(string? value) =>
        int.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result)
            ? result
            : 0;

    private static DateTime TryParseDate(string? value) =>
        DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var result)
            ? result
            : DateTime.MinValue;
}
