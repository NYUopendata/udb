# SirdJointDualDegreeCase108Controller Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/SirdJointDualDegreeCase108Controller.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `ISirdJointDualDegreeCase108Service` -> IP_Web.Domain.Student/ServiceLayer/Interface/ISirdJointDualDegreeCase108Service.cs

## Service Implementation Paths

- `SirdJointDualDegreeCase108Service` -> IP_Web.Domain.Student/ServiceLayer/SirdJointDualDegreeCase108Service.cs

## Fourth Layer Chain

### `ISirdJointDualDegreeCase108Service`

- service file：`IP_Web.Domain.Student/ServiceLayer/SirdJointDualDegreeCase108Service.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_S_SIRD_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_SIRD_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW.cs
- constructor deps：ISirdJointDualDegreeCase108, IReportDisplayFormService, SirdJointDualDegreeCase108DefinitionCollection
- open data interfaces：ISirdJointDualDegreeCase108
  - `ISirdJointDualDegreeCase108` -> IP_Web.Domain.Student/OpenData/Interface/ISirdJointDualDegreeCase108.cs
- parameter requests：SirdJointDualDegreeCaseParameterRequest
  - `SirdJointDualDegreeCaseParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/SirdJointDualDegreeCaseParameterRequest.cs
- card models：SirdJointDualDegreeCaseCardModel
  - `SirdJointDualDegreeCaseCardModel` -> IP_Web.Domain.Student/ServiceLayer/ToruCard/SirdJointDualDegreeCaseCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdJointDualDegreeCase108` implementation：`IP_Web.Domain.Student/OpenData/SirdJointDualDegreeCase108.cs`
    - repository base：`RepositoryBase<OPENDATA_S_SIRD_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_S_SIRD_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_SIRD_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/SirdJointDualDegreeCaseViewModel.cs
- `SirdJointDualDegreeCase108DefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdJointDualDegreeCase108DefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
