namespace BackendChallenge.Api.Domain.Utils;

public static class PhoneNormalizer
{
    public static string? ToE164(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return null;

        var digits = new string(input.Where(char.IsDigit).ToArray());

        if (string.IsNullOrWhiteSpace(digits))
            return null;

        if (!digits.StartsWith("55"))
            digits = "55" + digits;

        return "+" + digits;
    }
}
