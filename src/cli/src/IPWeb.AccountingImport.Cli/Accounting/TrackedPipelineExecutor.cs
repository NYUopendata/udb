using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Pipeline;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class TrackedPipelineExecutor
{
    public TOutput Run<TInput, TOutput>(
        string stageName,
        IStage<TInput, TOutput> stage,
        TInput input,
        Func<TInput, int> inputCount,
        Func<TOutput, int> outputCount,
        IList<StageTrace> traces)
    {
        var output = stage.Execute(input);
        traces.Add(new StageTrace(stageName, inputCount(input), outputCount(output)));
        return output;
    }
}
