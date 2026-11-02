# InstitutionalEvaluationCycleTech2Controller Structure

## Constructor 依賴

- `IInstitutionalEvaluationCycleTech2Service`
  介面：IP_Web.Domain.Evaluation/ServiceLayer/Interface/IInstitutionalEvaluationCycleTech2Service.cs
  實作：IP_Web.Domain.Evaluation/ServiceLayer/InstitutionalEvaluationCycleTech2Service.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<InstitutionalEvaluationCycleTech2ViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<InstitutionalEvaluationCycleTech2ViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<InstitutionalEvaluationCycleTech2ViewModel>

## DefinitionCollection

- `InstitutionalEvaluationCycleTech2DefinitionCollection` -> IP_Web.Domain.Evaluation/ServiceLayer/StatDefinition/InstitutionalEvaluationCycleTech2DefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"InstitutionalEvaluationCycleTech2"`
- `FormModel.DisplayForm` <- `"_PartialInstitutionalEvaluationCycleTech2List"`
- `FormModel.FilterForm` <- `"_PartialInstitutionalEvaluationCycleTech2Filter"`
- `FormModel.RptType` <- `"校務評鑑"`
- `FormModel.DefinitionCollection` <- `InstitutionalEvaluationCycleTech2DefinitionCollection`
- `FormModel.Entity` <- `new InstitutionalEvaluationCycleTech2ViewModel()`
- `FormModel.DataList` <- `dataList.AsPagination(DefaultPageNumber, DefaultPageSize)`

## ViewBag 指派

- `ViewBag.UpdateTime` <- `EvaluationUrl.GetFinUrlUpdateTime()`

*最後更新：2026-07-09*
