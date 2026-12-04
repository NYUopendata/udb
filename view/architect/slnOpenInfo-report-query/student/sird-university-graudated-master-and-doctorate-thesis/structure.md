# SirdUniversityGraudatedMasterAndDoctorateThesisController Structure

## Constructor 依賴

- `ISirdCollegeGrandPeopleService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdCollegeGrandPeopleService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdCollegeGrandPeopleService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityGraudatedMasterAndDoctorateThesisViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityGraudatedMasterAndDoctorateThesisViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `SirdUniversityGraudatedMasterAndDoctorateThesisDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdUniversityGraudatedMasterAndDoctorateThesisDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityGraudatedMasterAndDoctorateThesis"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityGraudatedMasterAndDoctorateThesisList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityGraudatedMasterAndDoctorateThesisFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `sirdUniversityGraudatedMasterAndDoctorateThesisDefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityGraudatedMasterAndDoctorateThesisViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList, "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
