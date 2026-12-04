# MoePrivateUniversityInsideRegularTeacherPayAndRateController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/MoePrivateUniversityInsideRegularTeacherPayAndRateController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `IMoePrivateUniversityInsideRegularTeacherPayAndRateService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/IMoePrivateUniversityInsideRegularTeacherPayAndRateService.cs

## Service Implementation Paths

- `MoePrivateUniversityInsideRegularTeacherPayAndRateService` -> IP_Web.Domain.Teacher/ServiceLayer/MoePrivateUniversityInsideRegularTeacherPayAndRateService.cs

## Fourth Layer Chain

### `IMoePrivateUniversityInsideRegularTeacherPayAndRateService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/MoePrivateUniversityInsideRegularTeacherPayAndRateService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_T_MOE_PRIVATE_UNIVERSITY_INSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_MOE_PRIVATE_UNIVERSITY_INSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW.cs
- constructor deps：IMoePrivateUniversityInsideRegularTeacherPayAndRate, IReportDisplayFormService, MoePrivateUniversityInsideRegularTeacherPayAndRateDefinitionCollection
- open data interfaces：IMoePrivateUniversityInsideRegularTeacherPayAndRate
  - `IMoePrivateUniversityInsideRegularTeacherPayAndRate` -> IP_Web.Domain.Teacher/OpenData/Interface/IMoePrivateUniversityInsideRegularTeacherPayAndRate.cs
- parameter requests：MoePrivateUniversityInsideRegularTeacherPayAndRateParameterRequest
  - `MoePrivateUniversityInsideRegularTeacherPayAndRateParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/MoePrivateUniversityInsideRegularTeacherPayAndRateParameterRequest.cs
- card models：MoePrivateUniversityInsideRegularTeacherPayAndRateCardModel
  - `MoePrivateUniversityInsideRegularTeacherPayAndRateCardModel` -> IP_Web.Domain.Teacher/ServiceLayer/ToruCard/MoePrivateUniversityInsideRegularTeacherPayAndRateCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IMoePrivateUniversityInsideRegularTeacherPayAndRate` implementation：`IP_Web.Domain.Teacher/OpenData/MoePrivateUniversityInsideRegularTeacherPayAndRate.cs`
    - repository base：`RepositoryBase<OPENDATA_T_MOE_PRIVATE_UNIVERSITY_INSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_T_MOE_PRIVATE_UNIVERSITY_INSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_MOE_PRIVATE_UNIVERSITY_INSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel.cs
- `MoePrivateUniversityInsideRegularTeacherPayAndRateDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/MoePrivateUniversityInsideRegularTeacherPayAndRateDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
