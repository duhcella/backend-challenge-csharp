using BackendChallenge.Api.Contracts.Responses;
using BackendChallenge.Api.Domain.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;

namespace BackendChallenge.UnitTests.TestHost;

public sealed class ChallengeApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IHostedService>();
            services.RemoveAll<InMemoryUserStore>();
            services.RemoveAll<DataLoadState>();

            var store = new InMemoryUserStore();
            store.SetUsers(BuildUsers());

            var dataLoadState = new DataLoadState();
            dataLoadState.MarkAsLoaded();

            services.AddSingleton(store);
            services.AddSingleton(dataLoadState);
        });
    }

    private static IReadOnlyCollection<ProcessedUserResponse> BuildUsers()
    {
        return
        [
            new ProcessedUserResponse
            {
                Type = "special",
                Gender = "female",
                Name = new NameResponse
                {
                    Title = "mrs",
                    First = "Ione",
                    Last = "Costa"
                },
                Location = new LocationResponse
                {
                    Region = "norte",
                    Street = "Rua A, 100",
                    City = "Manaus",
                    State = "Amazonas",
                    Postcode = "69000000",
                    Coordinates = new CoordinatesResponse
                    {
                        Latitude = "-40.0",
                        Longitude = "-10.0"
                    },
                    Timezone = new TimezoneResponse
                    {
                        Offset = "-04:00",
                        Description = "Amazon Time"
                    }
                },
                Email = "ione.costa@example.com",
                Birthday = new DateTime(1985, 1, 10, 0, 0, 0, DateTimeKind.Utc),
                Registered = new DateTime(2020, 5, 10, 0, 0, 0, DateTimeKind.Utc),
                TelephoneNumbers = ["+5592999999999"],
                MobileNumbers = ["+5592988888888"],
                Picture = new PictureResponse
                {
                    Large = "https://example.com/ione-large.jpg",
                    Medium = "https://example.com/ione-medium.jpg",
                    Thumbnail = "https://example.com/ione-thumb.jpg"
                },
                Nationality = "BR"
            },
            new ProcessedUserResponse
            {
                Type = "normal",
                Gender = "male",
                Name = new NameResponse
                {
                    Title = "mr",
                    First = "Carlos",
                    Last = "Silva"
                },
                Location = new LocationResponse
                {
                    Region = "sul",
                    Street = "Rua B, 200",
                    City = "Curitiba",
                    State = "Paraná",
                    Postcode = "80000000",
                    Coordinates = new CoordinatesResponse
                    {
                        Latitude = "-50.0",
                        Longitude = "-30.0"
                    },
                    Timezone = new TimezoneResponse
                    {
                        Offset = "-03:00",
                        Description = "Brasilia Time"
                    }
                },
                Email = "carlos.silva@example.com",
                Birthday = new DateTime(1990, 2, 20, 0, 0, 0, DateTimeKind.Utc),
                Registered = new DateTime(2021, 6, 15, 0, 0, 0, DateTimeKind.Utc),
                TelephoneNumbers = ["+5541999999999"],
                MobileNumbers = ["+5541988888888"],
                Picture = new PictureResponse
                {
                    Large = "https://example.com/carlos-large.jpg",
                    Medium = "https://example.com/carlos-medium.jpg",
                    Thumbnail = "https://example.com/carlos-thumb.jpg"
                },
                Nationality = "BR"
            },
            new ProcessedUserResponse
            {
                Type = "laborious",
                Gender = "female",
                Name = new NameResponse
                {
                    Title = "ms",
                    First = "Ana",
                    Last = "Souza"
                },
                Location = new LocationResponse
                {
                    Region = "sudeste",
                    Street = "Rua C, 300",
                    City = "São Paulo",
                    State = "São Paulo",
                    Postcode = "10000000",
                    Coordinates = new CoordinatesResponse
                    {
                        Latitude = "0",
                        Longitude = "0"
                    },
                    Timezone = new TimezoneResponse
                    {
                        Offset = "-03:00",
                        Description = "Brasilia Time"
                    }
                },
                Email = "ana.souza@example.com",
                Birthday = new DateTime(1995, 3, 5, 0, 0, 0, DateTimeKind.Utc),
                Registered = new DateTime(2022, 7, 20, 0, 0, 0, DateTimeKind.Utc),
                TelephoneNumbers = ["+5511999999999"],
                MobileNumbers = ["+5511988888888"],
                Picture = new PictureResponse
                {
                    Large = "https://example.com/ana-large.jpg",
                    Medium = "https://example.com/ana-medium.jpg",
                    Thumbnail = "https://example.com/ana-thumb.jpg"
                },
                Nationality = "BR"
            }
        ];
    }
}