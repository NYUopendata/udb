# SirdSchoolFeesChargesStandardsController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/School/SirdSchoolFeesChargesStandardsController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.School/IP_Web.Domain.School.csproj`

## Service Interface Paths

- `ISirdSchoolFeesChargesStandardsService` -> IP_Web.Domain.School/ServiceLayer/Interface/ISirdSchoolFeesChargesStandardsService.cs

## Service Implementation Paths

- `SirdSchoolFeesChargesStandardsService` -> IP_Web.Domain.School/ServiceLayer/SirdSchoolFeesChargesStandardsService.cs

## Fourth Layer Chain

### `ISirdSchoolFeesChargesStandardsService`

- service file：`IP_Web.Domain.School/ServiceLayer/SirdSchoolFeesChargesStandardsService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW.cs
- constructor deps：ISirdSchoolFeesChargesStandards, IReportDisplayFormService, SirdSchoolFeesChargesStandardsDefinitionCollection
- open data interfaces：ISirdSchoolFeesChargesStandards
  - `ISirdSchoolFeesChargesStandards` -> IP_Web.Domain.School/OpenData/Interface/ISirdSchoolFeesChargesStandards.cs
- parameter requests：SirdSchoolFeesChargesStandardsParameterRequest
  - `SirdSchoolFeesChargesStandardsParameterRequest` -> IP_Web.Domain.School/ServiceLayer/PageParameter/SirdSchoolFeesChargesStandardsParameterRequest.cs
- card models：SirdSchoolFeesChargesStandardsCardModel
  - `SirdSchoolFeesChargesStandardsCardModel` -> IP_Web.Domain.School/ServiceLayer/ToruCard/SirdSchoolFeesChargesStandardsCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdSchoolFeesChargesStandards` implementation：`IP_Web.Domain.School/OpenData/SirdSchoolFeesChargesStandards.cs`
    - repository base：`RepositoryBase<OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.School/ServiceLayer/ViewModel/SirdSchoolFeesChargesStandardsViewModel.cs
- `SirdSchoolFeesChargesStandardsDefinitionCollection`：IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdSchoolFeesChargesStandardsDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/school/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
