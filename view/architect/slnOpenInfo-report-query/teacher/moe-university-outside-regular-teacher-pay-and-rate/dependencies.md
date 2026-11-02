# MoeUniversityOutsideRegularTeacherPayAndRateController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/MoeUniversityOutsideRegularTeacherPayAndRateController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `IMoeUniversityOutsideRegularTeacherPayAndRateService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/IMoeUniversityOutsideRegularTeacherPayAndRateService.cs

## Service Implementation Paths

- `MoeUniversityOutsideRegularTeacherPayAndRateService` -> IP_Web.Domain.Teacher/ServiceLayer/MoeUniversityOutsideRegularTeacherPayAndRateService.cs

## Fourth Layer Chain

### `IMoeUniversityOutsideRegularTeacherPayAndRateService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/MoeUniversityOutsideRegularTeacherPayAndRateService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_T_MOE_UNIVERSITY_OUTSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_MOE_UNIVERSITY_OUTSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW.cs
- constructor deps：IMoeUniversityOutsideRegularTeacherPayAndRate, IReportDisplayFormService, MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection
- open data interfaces：IMoeUniversityOutsideRegularTeacherPayAndRate
  - `IMoeUniversityOutsideRegularTeacherPayAndRate` -> IP_Web.Domain.Teacher/OpenData/Interface/IMoeUniversityOutsideRegularTeacherPayAndRate.cs
- parameter requests：MoeUniversityOutsideRegularTeacherPayAndRateParameterRequest
  - `MoeUniversityOutsideRegularTeacherPayAndRateParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/MoeUniversityOutsideRegularTeacherPayAndRateParameterRequest.cs
- card models：MoeUniversityOutsideRegularTeacherPayAndRateCardModel
  - `MoeUniversityOutsideRegularTeacherPayAndRateCardModel` -> IP_Web.Domain.Teacher/ServiceLayer/ToruCard/MoeUniversityOutsideRegularTeacherPayAndRateCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IMoeUniversityOutsideRegularTeacherPayAndRate` implementation：`IP_Web.Domain.Teacher/OpenData/MoeUniversityOutsideRegularTeacherPayAndRate.cs`
    - repository base：`RepositoryBase<OPENDATA_T_MOE_UNIVERSITY_OUTSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_T_MOE_UNIVERSITY_OUTSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_MOE_UNIVERSITY_OUTSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/MoeUniversityOutsideRegularTeacherPayAndRateViewModel.cs
- `MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
