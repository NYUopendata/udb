# SirdProlongedStudyStudentController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Student/SirdProlongedStudyStudentController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`IP_Web.Domain.Student/IP_Web.Domain.Student.csproj`

## Service Interface Paths

- `ISirdProlongedStudyStudentService` -> IP_Web.Domain.Student/ServiceLayer/Interface/ISirdProlongedStudyStudentService.cs

## Service Implementation Paths

- `SirdProlongedStudyStudentService` -> IP_Web.Domain.Student/ServiceLayer/SirdProlongedStudyStudentService.cs

## Fourth Layer Chain

### `ISirdProlongedStudyStudentService`

- service file：`IP_Web.Domain.Student/ServiceLayer/SirdProlongedStudyStudentService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_S_SIRD_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_SIRD_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW.cs
- constructor deps：ISirdProlongedStudyStudent, IReportDisplayFormService, SirdProlongedStudyStudentDefinitionCollection
- open data interfaces：ISirdProlongedStudyStudent
  - `ISirdProlongedStudyStudent` -> IP_Web.Domain.Student/OpenData/Interface/ISirdProlongedStudyStudent.cs
- parameter requests：SirdProlongedStudyStudentParameterRequest
  - `SirdProlongedStudyStudentParameterRequest` -> IP_Web.Domain.Student/ServiceLayer/PageParameter/SirdProlongedStudyStudentParameterRequest.cs
- card models：SirdProlongedStudyStudentCardModel
  - `SirdProlongedStudyStudentCardModel` -> IP_Web.Domain.Student/ServiceLayer/ToruCard/SirdProlongedStudyStudentCardModel.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs
- open data implementation chain：
  - `ISirdProlongedStudyStudent` implementation：`IP_Web.Domain.Student/OpenData/SirdProlongedStudyStudent.cs`
    - repository base：`RepositoryBase<OPENDATA_S_SIRD_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW>`
    - repository base file：`IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs`
    - default context factory：`HeipContextFactory`
    - context factory file：`IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs`
    - IDbContextFactory：`IP_Web.DataAccess.Repository/Interface/IDbContextFactory.cs`
    - IReadOnlyRepository：`IP_Web.Domain/Repository/Interface/IReadOnlyRepository.cs`
    - interface entity：`OPENDATA_S_SIRD_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW`
    - interface entity paths：IP_Web.DataAccess.Heip/OPENDATA_S_SIRD_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW.cs

## ViewModel / Definition Paths

- view model：IP_Web.Domain.Student/ServiceLayer/ViewModel/SirdProlongedStudyStudentViewModel.cs
- `SirdProlongedStudyStudentDefinitionCollection`：IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdProlongedStudyStudentDefinitionCollection.cs

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/student/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
