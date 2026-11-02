# SirdUniversityRegularTeacherActivitiesController Dependencies

## File Path Chain

- controller：`slnOpenInfo/Controllers/Report/Research/SirdUniversityRegularTeacherActivitiesController.cs`
- base controller：`slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs`
- app service bridge：`IP_Web.Service.Report/ReadOnlyAppReportService.cs`
- readonly app service interface：`Infrastructure/Service/Interface/IReadOnlyAppService.cs`
- readonly report model interface：`IP_Web.Domain/Report/WebExtension/Interface/IReadOnlyReportModel.cs`
- domain readonly service：IP_Web.Domain/Service/Report/ReadOnlyReportService.cs
- project：`Service/Research/IP_Web.Domain.Research/IP_Web.Domain.Research.csproj`

## Service Interface Paths

- `ISirdUniversityRegularTeacherActivitiesService` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdUniversityRegularTeacherActivitiesService.cs

## Service Implementation Paths

- `SirdUniversityRegularTeacherActivitiesService` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdUniversityRegularTeacherActivitiesService.cs

## Fourth Layer Chain

### `ISirdUniversityRegularTeacherActivitiesService`

- service file：`Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdUniversityRegularTeacherActivitiesService.cs`
- base class：`ReadOnlyReportService`
- base entity：`OPENDATA_R_SIRD_UNIVERSITY_REGULAR_TEACHER_ACTIVITIES_REPORT_VIEW`
- base entity paths：IP_Web.DataAccess.Heip/OPENDATA_R_SIRD_UNIVERSITY_REGULAR_TEACHER_ACTIVITIES_REPORT_VIEW.cs
- constructor deps：未解析
- parameter requests：SirdUniversityRegularTeacherActivitiesParameterRequest
  - `SirdUniversityRegularTeacherActivitiesParameterRequest` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/PageParameter/SirdUniversityRegularTeacherActivitiesParameterRequest.cs
- report display form service interface：IP_Web.Service.ReportBase/Interface/IReportDisplayFormService.cs
- current state specification：IP_Web.Service.ReportBase/Specifications/CurrentStateSpecification.cs

## ViewModel / Definition Paths

- view model：Service/Research/IP_Web.Domain.Research/ServiceLayer/ViewModel/SirdUniversityRegularTeacherActivitiesViewModel.cs
- `SirdUniversityRegularTeacherActivitiesDefinitionCollection`：未解析

## Artifact 回鏈

- category artifact：`view/architect/slnOpenInfo-report-query/research/index.md`
- top matrix：`view/architect/slnOpenInfo-report-query/dependency-matrix.json`

*最後更新：2026-07-09*
