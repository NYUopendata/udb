# SirdJointDualTransnationalDegreeController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/SirdJointDualTransnationalDegreeController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `ISirdJointDualTransnationalDegreeService` -> IP_Web.Domain.Student/ServiceLayer/Interface/ISirdJointDualTransnationalDegreeService.cs

## Service Implementation Paths

- `SirdJointDualTransnationalDegreeService` -> IP_Web.Domain.Student/ServiceLayer/SirdJointDualTransnationalDegreeService.cs

## Fourth Layer Chain

### `ISirdJointDualTransnationalDegreeService`

- service file：`IP_Web.Domain.Student/ServiceLayer/SirdJointDualTransnationalDegreeService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_S_SIRD_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_SIRD_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW.cs
- constructor deps：ISirdJointDualTransnationalDegree, IReportDisplayFormService, SirdJointDualTransnationalDegreeDefinitionCollection
- open data interfaces：ISirdJointDualTransnationalDegree
  - `ISirdJointDualTransnationalDegree` -> IP_Web.Domain.Student/OpenData/Interface/ISirdJointDualTransnationalDegree.cs
- parameter requests：SirdJointDualTransnationalDegreeParameterRequest
  - `SirdJointDualTransnationalDegreeParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/SirdJointDualTransnationalDegreeParameterRequest.cs
- card models：SirdJointDualTransnationalDegreeCardModel
  - `SirdJointDualTransnationalDegreeCardModel` -> IP_Web.Domain.Student/ServiceLayer/ToruCard/SirdJointDualTransnationalDegreeCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdJointDualTransnationalDegree` implementation：`IP_Web.Domain.Student/OpenData/SirdJointDualTransnationalDegree.cs`
    - repository base：`RepositoryBase<OPENDATA_S_SIRD_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_S_SIRD_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_SIRD_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/SirdJointDualTransnationalDegreeViewModel.cs
- `SirdJointDualTransnationalDegreeDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdJointDualTransnationalDegreeDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
