# InstitutionalEvaluationCycle3Controller Structure

## Constructor 依賴

- `IInstitutionalEvaluationCycle3Service`
  介面：IP_Web.Domain.Evaluation/ServiceLayer/Interface/IInstitutionalEvaluationCycle3Service.cs
  實作：IP_Web.Domain.Evaluation/ServiceLayer/InstitutionalEvaluationCycle3Service.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<InstitutionalEvaluationCycle3ViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<InstitutionalEvaluationCycle3ViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<InstitutionalEvaluationCycle3ViewModel>

## DefinitionCollection

- `InstitutionalEvaluationCycle3DefinitionCollection` -> IP_Web.Domain.Evaluation/ServiceLayer/StatDefinition/InstitutionalEvaluationCycle3DefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"InstitutionalEvaluationCycle3"`
- `FormModel.DisplayForm` <- `"_PartialInstitutionalEvaluationCycle3List"`
- `FormModel.FilterForm` <- `"_PartialInstitutionalEvaluationCycle3Filter"`
- `FormModel.RptType` <- `"校務評鑑"`
- `FormModel.DefinitionCollection` <- `InstitutionalEvaluationCycle3DefinitionCollection`
- `FormModel.Entity` <- `new InstitutionalEvaluationCycle3ViewModel()`
- `FormModel.DataList` <- `dataList.AsPagination(DefaultPageNumber, DefaultPageSize)`

## ViewBag 指派

- `ViewBag.UpdateTime` <- `EvaluationUrl.GetFinUrlUpdateTime()`

*最後更新：2026-07-09*
