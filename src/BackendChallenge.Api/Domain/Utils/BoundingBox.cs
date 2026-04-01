namespace BackendChallenge.Api.Domain.Utils;

public readonly record struct BoundingBox(
    decimal MinLatitude,
    decimal MinLongitude,
    decimal MaxLatitude,
    decimal MaxLongitude)
{
    public bool Contains(decimal latitude, decimal longitude) =>
        latitude >= MinLatitude &&
        latitude <= MaxLatitude &&
        longitude >= MinLongitude &&
        longitude <= MaxLongitude;
}
