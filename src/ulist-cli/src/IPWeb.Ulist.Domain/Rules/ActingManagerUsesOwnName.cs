using IPWeb.Ulist.Domain.Primitives;
namespace IPWeb.Ulist.Domain.Rules;

public static class ActingManagerUsesOwnName
{
    public static string? Apply(YesOrNo agency, PersonName name, string? legacyAgentName)
        => agency.Value == "Y" ? name.Value : string.IsNullOrEmpty(legacyAgentName) ? "無" : legacyAgentName;
}
