# 教職類 Dependencies

## Domain Chain

```text
教職類 controllers
-> ReportBaseController<TViewModel>
-> IReadOnlyAppService<TViewModel>
-> IP_Web.Service.Report.ReadOnlyAppReportService<TViewModel>
-> IP_Web.Domain.Service.Report.ReadOnlyReportService<...>
-> IP_Web.Domain.Teacher.ServiceLayer.*
-> IP_Web.DataAccess.Repository + IP_Web.DataAccess.IP/Heip
```

## 類別樣本鏈

- `MoePrivateUniversityInsideRegularTeacherPayAndRateController` -> `IMoePrivateUniversityInsideRegularTeacherPayAndRateService` -> `MoePrivateUniversityInsideRegularTeacherPayAndRateDefinitionCollection`
- `MoeUniversityOutsideRegularTeacherPayAndRateController` -> `IMoeUniversityOutsideRegularTeacherPayAndRateService` -> `MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection`
- `SirdActualTeachingMoreThanBasicTeachHoursController` -> `ISirdActualTeachingMoreThanBasicTeachHoursService` -> `SirdActualTeachingMoreThanBasicTeachHoursDefinitionCollection`
- `SirdEmplotmentCounselorController` -> `ISirdEmplotmentCounselorService` -> `SirdEmplotmentCounselorDefinitionCollection`
- `SirdFullTeacherArrearsController` -> `ISirdFullTeacherArrearsService` -> `SirdFullTeacherArrearsDefinitionCollection`
- `SirdPrivateUniversityBackPayController` -> `ISirdPrivateUniversityBackPayService` -> `SirdPrivateUniversityBackPayDefinitionCollection`

## 類別判讀

- 對應 domain project：`IP_Web.Domain.Teacher`
- 大多數 controller 只是把這個 domain project 的 service/view model/definition collection 掛進共通 MVC 基底。
- 若要繼續往下追，可從 `inventory.md` 中任一 controller 對應的 service 介面切入。

*最後更新：2026-07-09*
