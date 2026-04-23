namespace IPWeb.AccountingImport.Cli.Accounting;

public interface IUniversityKeyResolver
{
    string Mode { get; }

    string Resolve(string universityId);
}

public sealed class PassthroughUniversityKeyResolver : IUniversityKeyResolver
{
    public string Mode => "Passthrough";

    public string Resolve(string universityId) => universityId;
}
