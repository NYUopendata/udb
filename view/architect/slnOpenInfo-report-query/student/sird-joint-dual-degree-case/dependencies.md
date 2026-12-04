# SirdJointDualDegreeCaseController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/SirdJointDualDegreeCaseController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `ISirdJointDualDegreeCaseService` -> IP_Web.Domain.Student/ServiceLayer/Interface/ISirdJointDualDegreeCaseService.cs

## Service Implementation Paths

- `SirdJointDualDegreeCaseService` -> IP_Web.Domain.Student/ServiceLayer/SirdJointDualDegreeCaseService.cs

## Fourth Layer Chain

### `ISirdJointDualDegreeCaseService`

- service file：`IP_Web.Domain.Student/ServiceLayer/SirdJointDualDegreeCaseService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW.cs
- constructor deps：ISirdJointDualDegreeCase, IReportDisplayFormService, SirdJointDualDegreeCaseDefinitionCollection
- open data interfaces：ISirdJointDualDegreeCase
  - `ISirdJointDualDegreeCase` -> IP_Web.Domain.Student/OpenData/Interface/ISirdJointDualDegreeCase.cs
- parameter requests：SirdJointDualDegreeCaseParameterRequest
  - `SirdJointDualDegreeCaseParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/SirdJointDualDegreeCaseParameterRequest.cs
- card models：SirdJointDualDegreeCaseCardModel
  - `SirdJointDualDegreeCaseCardModel` -> IP_Web.Domain.Student/ServiceLayer/ToruCard/SirdJointDualDegreeCaseCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdJointDualDegreeCase` implementation：`IP_Web.Domain.Student/OpenData/SirdJointDualDegreeCase.cs`
    - repository base：`RepositoryBase<OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/SirdJointDualDegreeCaseViewModel.cs
- `SirdJointDualDegreeCaseDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdJointDualDegreeCaseDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
