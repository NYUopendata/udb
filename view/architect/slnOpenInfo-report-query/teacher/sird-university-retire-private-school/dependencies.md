# SirdUniversityRetirePrivateSchoolController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Teahcer/SirdUniversityRetirePrivateSchoolController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Teacher/IP_Web.Domain.Teacher.csproj`

## Service Interface Paths

- `ISirdUniversityRetirePrivateSchoolService` -> IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityRetirePrivateSchoolService.cs

## Service Implementation Paths

- `SirdUniversityRetirePrivateSchoolService` -> IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityRetirePrivateSchoolService.cs

## Fourth Layer Chain

### `ISirdUniversityRetirePrivateSchoolService`

- service file：`IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityRetirePrivateSchoolService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_T_SIRD_UNIVERSITY_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_SIRD_UNIVERSITY_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW.cs
- constructor deps：ISirdUniversityRetirePrivateSchool, IReportDisplayFormService, SirdUniversityRetirePrivateSchoolDefinitionCollection
- open data interfaces：ISirdUniversityRetirePrivateSchool
  - `ISirdUniversityRetirePrivateSchool` -> IP_Web.Domain.Teacher/OpenData/Interface/ISirdUniversityRetirePrivateSchool.cs
- parameter requests：SirdUniversityRetirePrivateSchoolParameterRequest
  - `SirdUniversityRetirePrivateSchoolParameterRequest` -> IP_Web.Domain.Teacher/ServiceLayer/PageParameter/SirdUniversityRetirePrivateSchoolParameterRequest.cs
- card models：SirdUniversityRetirePrivateSchoolCardModel
  - `SirdUniversityRetirePrivateSchoolCardModel` -> IP_Web.Domain.Teacher/ServiceLayer/ToruCard/SirdUniversityRetirePrivateSchoolCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdUniversityRetirePrivateSchool` implementation：`IP_Web.Domain.Teacher/OpenData/SirdUniversityRetirePrivateSchool.cs`
    - repository base：`RepositoryBase<OPENDATA_T_SIRD_UNIVERSITY_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_T_SIRD_UNIVERSITY_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_T_SIRD_UNIVERSITY_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Teacher/ServiceLayer/ViewModel/SirdUniversityRetirePrivateSchoolViewModel.cs
- `SirdUniversityRetirePrivateSchoolDefinitionCollection`：IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityRetirePrivateSchoolDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/teacher/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
