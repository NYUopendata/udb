namespace IPWeb.AccountingImport.Contracts.Pipeline;

public interface IStage<in TInput, out TOutput>
{
    TOutput Execute(TInput input);
}
