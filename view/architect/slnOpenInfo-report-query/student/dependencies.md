# 學生類 Dependencies

## Domain Chain

```text
學生類 controllers
-> ReportBaseController<TViewModel>
-> IReadOnlyAppService<TViewModel>
-> IP_Web.Service.Report.ReadOnlyAppReportService<TViewModel>
-> IP_Web.Domain.Service.Report.ReadOnlyReportService<...>
-> IP_Web.Domain.Student.ServiceLayer.*
-> IP_Web.DataAccess.Repository + IP_Web.DataAccess.IP/Heip
```

## 類別樣本鏈

- `SirdCollegeGrandPeopleController` -> `ISirdCollegeGrandPeopleService` -> `SirdCollegeGrandPeopleDefinitionCollection`
- `SirdContinuingEducationAndExchangeStudent108Controller` -> `ISirdContinuingEducationAndExchangeStudent108Service` -> `SirdContinuingEducationAndExchangeStudent108DefinitionCollection`
- `SirdContinuingEducationAndExchangeStudentController` -> `ISirdContinuingEducationAndExchangeStudentService` -> `SirdContinuingEducationAndExchangeStudentDefinitionCollection`
- `SirdFreshmanSourceController` -> `ISirdFreshmanSourceService` -> `SirdFreshmanSourceDefinitionCollection`
- `SirdGraudatedMasterAndDoctorateThesisController` -> `ISirdCollegeGrandPeopleService` -> `SirdGraudatedMasterAndDoctorateThesisDefinitionCollection`
- `SirdInternshipRightsProtectionController` -> `ISirdInternshipRightsProtectionService` -> `SirdInternshipRightsProtectionDefinitionCollection`

## 類別判讀

- 對應 domain project：`IP_Web.Domain.Student`
- 大多數 controller 只是把這個 domain project 的 service/view model/definition collection 掛進共通 MVC 基底。
- 若要繼續往下追，可從 `inventory.md` 中任一 controller 對應的 service 介面切入。

*最後更新：2026-07-09*
