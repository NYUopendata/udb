# InstitutionalEvaluationCycle1Controller Structure

## Constructor 依賴

- `IInstitutionalEvaluationCycle1Service`
  介面：IP_Web.Domain.Evaluation/ServiceLayer/Interface/IInstitutionalEvaluationCycle1Service.cs
  實作：IP_Web.Domain.Evaluation/ServiceLayer/InstitutionalEvaluationCycle1Service.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<InstitutionalEvaluationCycle1ViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<InstitutionalEvaluationCycle1ViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<InstitutionalEvaluationCycle1ViewModel>

## DefinitionCollection

- `InstitutionalEvaluationCycle1DefinitionCollection` -> IP_Web.Domain.Evaluation/ServiceLayer/StatDefinition/InstitutionalEvaluationCycle1DefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"InstitutionalEvaluationCycle1"`
- `FormModel.DisplayForm` <- `"_PartialInstitutionalEvaluationCycle1List"`
- `FormModel.FilterForm` <- `"_PartialInstitutionalEvaluationCycle1Filter"`
- `FormModel.RptType` <- `"校務評鑑"`
- `FormModel.DefinitionCollection` <- `institutionalEvaluationCycle1DefinitionCollection`
- `FormModel.Entity` <- `new InstitutionalEvaluationCycle1ViewModel()`
- `FormModel.DataList` <- `dataList.AsPagination(DefaultPageNumber, DefaultPageSize)`

## ViewBag 指派

- 無明顯 ViewBag 指派

*最後更新：2026-07-09*
