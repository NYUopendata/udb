using IPWeb.AccountingImport.Contracts.Evaluation;

namespace IPWeb.AccountingImport.Cli.Evaluation;

public sealed class InstitutionalEvaluationImporter
{
    private readonly InstitutionalEvaluationSeedPipeline _pipeline;

    public InstitutionalEvaluationImporter(
        InstitutionalEvaluationWorksheetReader reader,
        IInstitutionalEvaluationUniversityKeyResolver universityKeyResolver,
        IInstitutionalEvaluationPersistence persistence)
        => _pipeline = new InstitutionalEvaluationSeedPipeline(reader, universityKeyResolver, persistence);

    public static InstitutionalEvaluationImporter CreateDefault(
        IInstitutionalEvaluationPersistence persistence,
        IInstitutionalEvaluationUniversityKeyResolver universityKeyResolver)
        => new(new InstitutionalEvaluationWorksheetReader(), universityKeyResolver, persistence);

    public InstitutionalEvaluationImportOutcome Import(InstitutionalEvaluationImportRequest request)
        => _pipeline.Import(request);
}
