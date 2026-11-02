# TourStatStudentStatisticsController Structure

## Constructor 依賴

- 無顯式 service 介面

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：未顯示
- `IReadOnlyReportModel<T>`：未顯示
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- 無可見 DefinitionCollection

## FormModel 指派

- `FormModel.DataList` <- `FilterDate.AsPagination(1, 10)`
- `FormModel.Entity` <- `new StatStudentViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME")`
- `ViewBag.BuildTypeList` <- `new SelectList(BuildTypeList.ToList(), "DATA_ID", "DATA_NAME")`
- `ViewBag.universityTypeList` <- `new SelectList(universityTypeList.ToList(), "DATA_ID", "DATA_NAME")`
- `ViewBag.universityList` <- `new SelectList(universityList.ToList(), "UNIVERSITY_KEY", "UNIVERSITY_NAME")`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
