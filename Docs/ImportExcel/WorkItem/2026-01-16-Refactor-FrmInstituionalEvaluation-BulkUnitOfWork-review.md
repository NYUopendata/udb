# Review Checklist - Refactor FrmInstituionalEvaluation Bulk Unit Of Work

Date: 2026-01-16

## Checklist
- [ ] dotnet build IP_Web.sln
- [ ] dotnet test IP_Web.sln
- [ ] dotnet test ImportExcel.IntegrationTests/ImportExcel.IntegrationTests.csproj
- [ ] Validate processor registration includes InstitutionalEvaluation
- [ ] Confirm bulk persistence uses unit-of-work commit/rollback semantics
- [ ] Update specification alignment verified
- [ ] Update changelog entry verified

## Review Notes
- Processor registration for InstitutionalEvaluation now depends on unit-of-work factory being provided; ensure all entry points supply it to avoid missing processor registration.
- Rollback/error path is not covered by current InstitutionalEvaluation integration tests.
- `dotnet build IP_Web.sln` failed because `servicesandwebapps/src/services/researchreport/intellectualproperty/intellectualproperty.infrastructure.csproj` is missing.
- `dotnet build ImportExcel/ImportExcel.csproj` failed due to missing .NET Framework 4.8 targeting pack.
