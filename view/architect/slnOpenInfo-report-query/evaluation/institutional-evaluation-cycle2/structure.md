# InstitutionalEvaluationCycle2Controller Structure

## Constructor 依賴

- `IInstitutionalEvaluationCycle2Service`
  介面：IP_Web.Domain.Evaluation/ServiceLayer/Interface/IInstitutionalEvaluationCycle2Service.cs
  實作：IP_Web.Domain.Evaluation/ServiceLayer/InstitutionalEvaluationCycle2Service.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<InstitutionalEvaluationCycle2ViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<InstitutionalEvaluationCycle2ViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<InstitutionalEvaluationCycle2ViewModel>

## DefinitionCollection

- `InstitutionalEvaluationCycle2DefinitionCollection` -> IP_Web.Domain.Evaluation/ServiceLayer/StatDefinition/InstitutionalEvaluationCycle2DefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"InstitutionalEvaluationCycle2"`
- `FormModel.DisplayForm` <- `"_PartialInstitutionalEvaluationCycle2List"`
- `FormModel.FilterForm` <- `"_PartialInstitutionalEvaluationCycle2Filter"`
- `FormModel.RptType` <- `"校務評鑑"`
- `FormModel.DefinitionCollection` <- `InstitutionalEvaluationCycle2DefinitionCollection`
- `FormModel.Entity` <- `new InstitutionalEvaluationCycle2ViewModel()`
- `FormModel.DataList` <- `dataList.AsPagination(DefaultPageNumber, DefaultPageSize)`

## ViewBag 指派

- 無明顯 ViewBag 指派

*最後更新：2026-07-09*
