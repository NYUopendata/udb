# StatForeignStudentGroupByIdentityController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/StatForeignStudentGroupByIdentityController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `IStatForeignStudentGroupByIdentityService` -> IP_Web.Domain.Student/ServiceLayer/Interface/IStatForeignStudentGroupByIdentityService.cs

## Service Implementation Paths

- `StatForeignStudentGroupByIdentityService` -> IP_Web.Domain.Student/ServiceLayer/StatForeignStudentGroupByIdentityService.cs

## Fourth Layer Chain

### `IStatForeignStudentGroupByIdentityService`

- service file：`IP_Web.Domain.Student/ServiceLayer/StatForeignStudentGroupByIdentityService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_REPORT_VIEW.cs
- constructor deps：IStatForeignStudentGroupByIdentity, IReportDisplayFormService, StatForeignStudentGroupByIdentityDefinitionCollection
- open data interfaces：IStatForeignStudentGroupByIdentity
  - `IStatForeignStudentGroupByIdentity` -> IP_Web.Domain.Student/OpenData/Interface/IStatForeignStudentGroupByIdentity.cs
- parameter requests：StatForeignStudentGroupByIdentityParameterRequest
  - `StatForeignStudentGroupByIdentityParameterRequest` -> 未解析
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `IStatForeignStudentGroupByIdentity` implementation：`IP_Web.Domain.Student/OpenData/StatForeignStudentGroupByIdentity.cs`
    - repository base：`RepositoryBase<OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/StatForeignStudentGroupByIdentityViewModel.cs
- `StatForeignStudentGroupByIdentityDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatForeignStudentGroupByIdentityDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
