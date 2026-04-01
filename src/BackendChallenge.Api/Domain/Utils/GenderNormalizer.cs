namespace BackendChallenge.Api.Domain.Utils;

public static class GenderNormalizer
{
    public static string? Normalize(string? gender) => gender?.Trim().ToLowerInvariant() switch
    {
        "male" => "M",
        "female" => "F",
        _ => null
    };
}
