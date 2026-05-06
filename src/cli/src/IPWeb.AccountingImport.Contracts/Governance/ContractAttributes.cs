namespace IPWeb.AccountingImport.Contracts.Governance;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum)]
public sealed class DataContractAttribute(string id) : Attribute
{
    public string Id { get; } = id;
}

[AttributeUsage(AttributeTargets.Class)]
public sealed class BehaviorContractAttribute(string id) : Attribute
{
    public string Id { get; } = id;
}

[AttributeUsage(AttributeTargets.Class)]
public sealed class StageAttribute(string name, StageBoundary boundary = StageBoundary.Pure) : Attribute
{
    public string Name { get; } = name;

    public StageBoundary Boundary { get; } = boundary;
}

[AttributeUsage(AttributeTargets.Class)]
public sealed class PerformanceAttribute(int maxRowsPerRun, int maxMillisecondsPerThousandRows) : Attribute
{
    public int MaxRowsPerRun { get; } = maxRowsPerRun;

    public int MaxMillisecondsPerThousandRows { get; } = maxMillisecondsPerThousandRows;
}

public enum StageBoundary
{
    Pure,
    Effect,
}
