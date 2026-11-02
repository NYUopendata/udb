# StatUniversityDropOutStudent_NewController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/StatUniversityDropOutStudent_NewController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `IStatUniversityDropOutStudent_NewService` -> IP_Web.Domain.Student/ServiceLayer/Interface/IStatUniversityDropOutStudent_NewService.cs

## Service Implementation Paths

- `StatUniversityDropOutStudent_NewService` -> IP_Web.Domain.Student/ServiceLayer/StatUniversityDropOutStudent_NewService.cs

## Fourth Layer Chain

### `IStatUniversityDropOutStudent_NewService`

- service file：`IP_Web.Domain.Student/ServiceLayer/StatUniversityDropOutStudent_NewService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW_NEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW_NEW.cs
- constructor deps：IStatUniversityDropOutStudent_New, IReportDisplayFormService, StatUniversityDropOutStudent_NewDefinitionCollection
- open data interfaces：IStatUniversityDropOutStudent_New
  - `IStatUniversityDropOutStudent_New` -> IP_Web.Domain.Student/OpenData/Interface/IStatUniversityDropOutStudent_New.cs
- parameter requests：StatDropOutStudentParameterRequest
  - `StatDropOutStudentParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/StatDropOutStudentParameterRequest.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatUniversityDropOutStudent_New` implementation：`IP_Web.Domain.Student/OpenData/StatUniversityDropOutStudent_New.cs`
    - repository base：`RepositoryBase<OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW_NEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW_NEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW_NEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/StatUniversityDropOutStudent_NewViewModel.cs
- `StatUniversityDropOutStudent_NewDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatUniversityDropOutStudent_NewDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
