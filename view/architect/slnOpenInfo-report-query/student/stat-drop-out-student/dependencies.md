# StatDropOutStudentController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/StatDropOutStudentController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `IStatDropOutStudentService` -> IP_Web.Domain.Student/ServiceLayer/Interface/IStatDropOutStudentService.cs

## Service Implementation Paths

- `StatDropOutStudentService` -> IP_Web.Domain.Student/ServiceLayer/StatDropOutStudentService.cs

## Fourth Layer Chain

### `IStatDropOutStudentService`

- service file：`IP_Web.Domain.Student/ServiceLayer/StatDropOutStudentService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW.cs
- constructor deps：IStatDropOutStudent, IReportDisplayFormService, StatDropOutStudentDefinitionCollection
- open data interfaces：IStatDropOutStudent
  - `IStatDropOutStudent` -> IP_Web.Domain.Student/OpenData/Interface/IStatDropOutStudent.cs
- parameter requests：StatDropOutStudentParameterRequest
  - `StatDropOutStudentParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/StatDropOutStudentParameterRequest.cs
- card models：StatDropOutStudentCardModel
  - `StatDropOutStudentCardModel` -> IP_Web.Domain.Student/ServiceLayer/ToruCard/StatDropOutStudentCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatDropOutStudent` implementation：`IP_Web.Domain.Student/OpenData/StatDropOutStudent.cs`
    - repository base：`RepositoryBase<OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/StatDropOutStudentViewModel.cs
- `StatDropOutStudentDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatDropOutStudentDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
