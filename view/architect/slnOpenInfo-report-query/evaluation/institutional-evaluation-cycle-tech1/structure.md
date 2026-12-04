# InstitutionalEvaluationCycleTech1Controller Structure

## Constructor 依賴

- `IInstitutionalEvaluationCycleTech1Service`
  介面：IP_Web.Domain.Evaluation/ServiceLayer/Interface/IInstitutionalEvaluationCycleTech1Service.cs
  實作：IP_Web.Domain.Evaluation/ServiceLayer/InstitutionalEvaluationCycleTech1Service.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<InstitutionalEvaluationCycleTech1ViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<InstitutionalEvaluationCycleTech1ViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<InstitutionalEvaluationCycleTech1ViewModel>

## DefinitionCollection

- `InstitutionalEvaluationCycleTech1DefinitionCollection` -> IP_Web.Domain.Evaluation/ServiceLayer/StatDefinition/InstitutionalEvaluationCycleTech1DefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"InstitutionalEvaluationCycleTech1"`
- `FormModel.DisplayForm` <- `"_PartialInstitutionalEvaluationCycleTech1List"`
- `FormModel.FilterForm` <- `"_PartialInstitutionalEvaluationCycleTech1Filter"`
- `FormModel.RptType` <- `"校務評鑑"`
- `FormModel.DefinitionCollection` <- `InstitutionalEvaluationCycleTech1DefinitionCollection`
- `FormModel.Entity` <- `new InstitutionalEvaluationCycleTech1ViewModel()`
- `FormModel.DataList` <- `dataList.AsPagination(DefaultPageNumber, DefaultPageSize)`

## ViewBag 指派

- `ViewBag.UpdateTime` <- `EvaluationUrl.GetFinUrlUpdateTime()`

*最後更新：2026-07-09*
