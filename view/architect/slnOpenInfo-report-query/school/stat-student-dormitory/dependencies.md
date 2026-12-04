# StatStudentDormitoryController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/School/StatStudentDormitoryController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.School/IP_Web.Domain.School.csproj`

## Service Interface Paths

- `IStatStudentDormitoryService` -> IP_Web.Domain.School/ServiceLayer/Interface/IStatStudentDormitoryService.cs

## Service Implementation Paths

- `StatStudentDormitoryService` -> IP_Web.Domain.School/ServiceLayer/StatStudentDormitoryService.cs

## Fourth Layer Chain

### `IStatStudentDormitoryService`

- service file：`IP_Web.Domain.School/ServiceLayer/StatStudentDormitoryService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW.cs
- constructor deps：IStatStudentDormitory, IReportDisplayFormService, StatStudentDormitoryDefinitionCollection
- open data interfaces：IStatStudentDormitory
  - `IStatStudentDormitory` -> IP_Web.Domain.School/OpenData/Interface/IStatStudentDormitory.cs
- parameter requests：StatStudentDormitoryParameterRequest
  - `StatStudentDormitoryParameterRequest` -> IP_Web.Domain.School/ServiceLayer/PageParameter/StatStudentDormitoryParameterRequest.cs
- card models：StatStudentDormitoryCardModel
  - `StatStudentDormitoryCardModel` -> IP_Web.Domain.School/ServiceLayer/ToruCard/StatStudentDormitoryCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatStudentDormitory` implementation：`IP_Web.Domain.School/OpenData/StatStudentDormitory.cs`
    - repository base：`RepositoryBase<OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.School/ServiceLayer/ViewModel/StatStudentDormitoryViewModel.cs
- `StatStudentDormitoryDefinitionCollection`：IP_Web.Domain.School/ServiceLayer/StatDefinition/StatStudentDormitoryDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/school/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
