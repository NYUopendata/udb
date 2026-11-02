# SirdJointDualTransnationalDegree108Controller Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/SirdJointDualTransnationalDegree108Controller.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `ISirdJointDualTransnationalDegree108Service` -> IP_Web.Domain.Student/ServiceLayer/Interface/ISirdJointDualTransnationalDegree108Service.cs

## Service Implementation Paths

- `SirdJointDualTransnationalDegree108Service` -> IP_Web.Domain.Student/ServiceLayer/SirdJointDualTransnationalDegree108Service.cs

## Fourth Layer Chain

### `ISirdJointDualTransnationalDegree108Service`

- service file：`IP_Web.Domain.Student/ServiceLayer/SirdJointDualTransnationalDegree108Service.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_S_SIRD_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_SIRD_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW.cs
- constructor deps：ISirdJointDualTransnationalDegree108, IReportDisplayFormService, SirdJointDualTransnationalDegree108DefinitionCollection
- open data interfaces：ISirdJointDualTransnationalDegree108
  - `ISirdJointDualTransnationalDegree108` -> IP_Web.Domain.Student/OpenData/Interface/ISirdJointDualTransnationalDegree108.cs
- parameter requests：SirdJointDualTransnationalDegreeParameterRequest
  - `SirdJointDualTransnationalDegreeParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/SirdJointDualTransnationalDegreeParameterRequest.cs
- card models：SirdJointDualTransnationalDegreeCardModel
  - `SirdJointDualTransnationalDegreeCardModel` -> IP_Web.Domain.Student/ServiceLayer/ToruCard/SirdJointDualTransnationalDegreeCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdJointDualTransnationalDegree108` implementation：`IP_Web.Domain.Student/OpenData/SirdJointDualTransnationalDegree108.cs`
    - repository base：`RepositoryBase<OPENDATA_S_SIRD_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_S_SIRD_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_SIRD_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/SirdJointDualTransnationalDegree108ViewModel.cs
- `SirdJointDualTransnationalDegree108DefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdJointDualTransnationalDegree108DefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
