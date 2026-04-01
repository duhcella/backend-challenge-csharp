namespace BackendChallenge.Api.Domain.Utils;

public static class RegionResolver
{
    private static readonly Dictionary<string, string> StateToRegion = new()
    {
        ["acre"] = "norte",
        ["alagoas"] = "nordeste",
        ["amapa"] = "norte",
        ["amazonas"] = "norte",
        ["bahia"] = "nordeste",
        ["ceara"] = "nordeste",
        ["distrito federal"] = "centro-oeste",
        ["espirito santo"] = "sudeste",
        ["goias"] = "centro-oeste",
        ["maranhao"] = "nordeste",
        ["mato grosso"] = "centro-oeste",
        ["mato grosso do sul"] = "centro-oeste",
        ["minas gerais"] = "sudeste",
        ["para"] = "norte",
        ["paraiba"] = "nordeste",
        ["parana"] = "sul",
        ["pernambuco"] = "nordeste",
        ["piaui"] = "nordeste",
        ["rio de janeiro"] = "sudeste",
        ["rio grande do norte"] = "nordeste",
        ["rio grande do sul"] = "sul",
        ["rondonia"] = "norte",
        ["roraima"] = "norte",
        ["santa catarina"] = "sul",
        ["sao paulo"] = "sudeste",
        ["sergipe"] = "nordeste",
        ["tocantins"] = "norte"
    };

    public static string? Resolve(string? state)
    {
        var normalized = StateNormalizer.Normalize(state);
        return StateToRegion.TryGetValue(normalized, out var region) ? region : null;
    }
}
