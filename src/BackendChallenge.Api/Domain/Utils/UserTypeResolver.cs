using System.Globalization;

namespace BackendChallenge.Api.Domain.Utils;

public static class UserTypeResolver
{
    private static readonly BoundingBox SpecialBox1 =
        new(-46.361899m, -15.411580m, -34.276938m, -2.196998m);

    private static readonly BoundingBox SpecialBox2 =
        new(-52.997614m, -23.966413m, -44.428305m, -19.766959m);

    private static readonly BoundingBox NormalBox =
        new(-54.777426m, -34.016466m, -46.603598m, -26.155681m);

    public static string Resolve(string latitudeText, string longitudeText)
    {
        if (!decimal.TryParse(latitudeText, NumberStyles.Any, CultureInfo.InvariantCulture, out var latitude))
            return "laborious";

        if (!decimal.TryParse(longitudeText, NumberStyles.Any, CultureInfo.InvariantCulture, out var longitude))
            return "laborious";

        if (SpecialBox1.Contains(latitude, longitude) || SpecialBox2.Contains(latitude, longitude))
            return "special";

        if (NormalBox.Contains(latitude, longitude))
            return "normal";

        return "laborious";
    }
}
