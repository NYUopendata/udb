# SirdUniversityGraudatedMasterAndDoctorateThesisController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/SirdUniversityGraudatedMasterAndDoctorateThesisController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `ISirdCollegeGrandPeopleService` -> IP_Web.Domain.Student/ServiceLayer/Interface/ISirdCollegeGrandPeopleService.cs

## Service Implementation Paths

- `SirdCollegeGrandPeopleService` -> IP_Web.Domain.Student/ServiceLayer/SirdCollegeGrandPeopleService.cs

## Fourth Layer Chain

### `ISirdCollegeGrandPeopleService`

- service file：`IP_Web.Domain.Student/ServiceLayer/SirdCollegeGrandPeopleService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_S_SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO_VIEW.cs
- constructor deps：ISirdCollegeGrandPeople, IReportDisplayFormService, SirdCollegeGrandPeopleDefinitionCollection
- open data interfaces：ISirdCollegeGrandPeople
  - `ISirdCollegeGrandPeople` -> IP_Web.Domain.Student/OpenData/Interface/ISirdCollegeGrandPeople.cs
- parameter requests：SirdCollegeGrandPeopleParameterRequest
  - `SirdCollegeGrandPeopleParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/SirdCollegeGrandPeopleParameterRequest.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdCollegeGrandPeople` implementation：`IP_Web.Domain.Student/OpenData/SirdCollegeGrandPeople.cs`
    - repository base：`RepositoryBase<OPENDATA_S_SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_S_SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/SirdUniversityGraudatedMasterAndDoctorateThesisViewModel.cs
- `SirdUniversityGraudatedMasterAndDoctorateThesisDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdUniversityGraudatedMasterAndDoctorateThesisDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
