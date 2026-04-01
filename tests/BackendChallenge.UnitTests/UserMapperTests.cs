using BackendChallenge.Api.Domain.Models.Raw;
using BackendChallenge.Api.Mapping;
using FluentAssertions;
using System;
using Xunit;

namespace BackendChallenge.UnitTests;

public sealed class UserMapperTests
{
    [Fact]
    public void Map_ShouldNormalizeGenderAndStreet()
    {
        var rawUser = new RawUser
        {
            Gender = "male",
            Email = "teste@teste.com",
            Name = new RawName
            {
                Title = "Mr",
                First = "Eduardo",
                Last = "Cela"
            },
            Location = new RawLocation
            {
                State = "Santa Catarina",
                City = "Chapecó",
                Postcode = 89800000,
                Street = new RawStreet
                {
                    Name = "Rua Treze",
                    Number = "680"
                },
                Coordinates = new RawCoordinates
                {
                    Latitude = "-27.1000",
                    Longitude = "-52.6150"
                },
                Timezone = new RawTimezone
                {
                    Offset = "-03:00",
                    Description = "Brasilia Time"
                }
            },
            Dob = new RawDateValue
            {
                Date = new DateTime(1990, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            Registered = new RawDateValue
            {
                Date = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            Phone = "(49) 9999-9999",
            Cell = "(49) 99999-9999",
            Picture = new RawPicture
            {
                Large = "large.jpg",
                Medium = "medium.jpg",
                Thumbnail = "thumb.jpg"
            }
        };

        var result = UserMapper.Map(rawUser);

        result.Gender.Should().Be("M");
        result.Location.Street.Should().Be("680 Rua Treze");
    }
}