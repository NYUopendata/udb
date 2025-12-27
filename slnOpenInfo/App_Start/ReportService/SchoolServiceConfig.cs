using IP_Web.Domain.Report.WebExtension;
using IP_Web.Domain.Report.WebExtension.Interface;
using IP_Web.Domain.School.OpenData;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Domain.School.ServiceLayer;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Unity;

namespace OpenData.App_Start.ReportService
{
    public sealed class SchoolServiceConfig
    {
        public static void RegisterService(IUnityContainer container)
        {
            container.RegisterType<IReadOnlyReportModel<SirdSchoolFeesChargesStandardsViewModel>, ReadOnlyReportModel<SirdSchoolFeesChargesStandardsViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdSchoolFeesChargesStandards, SirdSchoolFeesChargesStandards>();
            container.RegisterType<ISirdSchoolFeesChargesStandardsService, SirdSchoolFeesChargesStandardsService>();
            container.RegisterType<SirdSchoolFeesChargesStandardsDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdSchoolFeesChargesStandardsViewModel>), typeof(ReadOnlyAppReportService<SirdSchoolFeesChargesStandardsViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdSchoolFeesChargesStandardsViewModel>), typeof(SirdSchoolFeesChargesStandardsService));

            container.RegisterType<IReadOnlyReportModel<SirdTuitionTollCollegeViewModel>, ReadOnlyReportModel<SirdTuitionTollCollegeViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdTuitionTollCollege, SirdTuitionTollCollege>();
            container.RegisterType<ISirdTuitionTollCollegeService, SirdTuitionTollCollegeService>();
            container.RegisterType<SirdTuitionTollCollegeDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdTuitionTollCollegeViewModel>), typeof(ReadOnlyAppReportService<SirdTuitionTollCollegeViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdTuitionTollCollegeViewModel>), typeof(SirdTuitionTollCollegeService));
            
            container.RegisterType<IReadOnlyReportModel<SirdTuitionTollCollege_NewViewModel>, ReadOnlyReportModel<SirdTuitionTollCollege_NewViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdTuitionTollCollege_New, SirdTuitionTollCollege_New>();
            container.RegisterType<ISirdTuitionTollCollege_NewService, SirdTuitionTollCollege_NewService>();
            container.RegisterType<SirdTuitionTollCollege_NewDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdTuitionTollCollege_NewViewModel>), typeof(ReadOnlyAppReportService<SirdTuitionTollCollege_NewViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdTuitionTollCollege_NewViewModel>), typeof(SirdTuitionTollCollege_NewService));

        
            container.RegisterType<IReadOnlyReportModel<SirdRequiredElectiveSubjectEarnViewModel>, ReadOnlyReportModel<SirdRequiredElectiveSubjectEarnViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdRequiredElectiveSubjectEarn, SirdRequiredElectiveSubjectEarn>();
            container.RegisterType<ISirdRequiredElectiveSubjectEarnService, SirdRequiredElectiveSubjectEarnService>();
            container.RegisterType<SirdRequiredElectiveSubjectEarnDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdRequiredElectiveSubjectEarnViewModel>), typeof(ReadOnlyAppReportService<SirdRequiredElectiveSubjectEarnViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdRequiredElectiveSubjectEarnViewModel>), typeof(SirdRequiredElectiveSubjectEarnService));

            container.RegisterType<IReadOnlyReportModel<SirdGraduateEarnViewModel>, ReadOnlyReportModel<SirdGraduateEarnViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdGraduateEarn, SirdGraduateEarn>();
            container.RegisterType<ISirdGraduateEarnService, SirdGraduateEarnService>();
            container.RegisterType<SirdGraduateEarnDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdGraduateEarnViewModel>), typeof(ReadOnlyAppReportService<SirdGraduateEarnViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdGraduateEarnViewModel>), typeof(SirdGraduateEarnService));

            container.RegisterType<IReadOnlyReportModel<SirdCoursesAndRatioViewModel>, ReadOnlyReportModel<SirdCoursesAndRatioViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdCoursesAndRatio, SirdCoursesAndRatio>();
            container.RegisterType<ISirdCoursesAndRatioService, SirdCoursesAndRatioService>();
            container.RegisterType<SirdCoursesAndRatioDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdCoursesAndRatioViewModel>), typeof(ReadOnlyAppReportService<SirdCoursesAndRatioViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdCoursesAndRatioViewModel>), typeof(SirdCoursesAndRatioService));

            container.RegisterType<IReadOnlyReportModel<StatLibaryViewModel>, ReadOnlyReportModel<StatLibaryViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatLibary, StatLibary>();
            container.RegisterType<IStatLibaryService, StatLibaryService>();
            container.RegisterType<StatLibaryDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatLibaryViewModel>), typeof(ReadOnlyAppReportService<StatLibaryViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatLibaryViewModel>), typeof(StatLibaryService));

            container.RegisterType<IReadOnlyReportModel<StatLibaryBookInforMationFundingViewModel>, ReadOnlyReportModel<StatLibaryBookInforMationFundingViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatLibaryBookInforMationFunding, StatLibaryBookInforMationFunding>();
            container.RegisterType<IStatLibaryBookInforMationFundingService, StatLibaryBookInforMationFundingService>();
            container.RegisterType<StatLibaryBookInforMationFundingDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatLibaryBookInforMationFundingViewModel>), typeof(ReadOnlyAppReportService<StatLibaryBookInforMationFundingViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatLibaryBookInforMationFundingViewModel>), typeof(StatLibaryBookInforMationFundingService));

            container.RegisterType<IReadOnlyReportModel<StatSchoolBuildingsAndAreaViewModel>, ReadOnlyReportModel<StatSchoolBuildingsAndAreaViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatSchoolBuildingsAndArea, StatSchoolBuildingsAndArea>();
            container.RegisterType<IStatSchoolBuildingsAndAreaService, StatSchoolBuildingsAndAreaService>();
            container.RegisterType<StatSchoolBuildingsAndAreaDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatSchoolBuildingsAndAreaViewModel>), typeof(ReadOnlyAppReportService<StatSchoolBuildingsAndAreaViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatSchoolBuildingsAndAreaViewModel>), typeof(StatSchoolBuildingsAndAreaService));

            container.RegisterType<IReadOnlyReportModel<StatStudentDormitoryViewModel>, ReadOnlyReportModel<StatStudentDormitoryViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatStudentDormitory, StatStudentDormitory>();
            container.RegisterType<IStatStudentDormitoryService, StatStudentDormitoryService>();
            container.RegisterType<StatStudentDormitoryDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatStudentDormitoryViewModel>), typeof(ReadOnlyAppReportService<StatStudentDormitoryViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatStudentDormitoryViewModel>), typeof(StatStudentDormitoryService));

            container.RegisterType<IReadOnlyReportModel<StatAccommodationStatusViewModel>, ReadOnlyReportModel<StatAccommodationStatusViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatAccommodationStatus, StatAccommodationStatus>();
            container.RegisterType<IStatAccommodationStatusService, StatAccommodationStatusService>();
            container.RegisterType<StatAccommodationStatusDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatAccommodationStatusViewModel>), typeof(ReadOnlyAppReportService<StatAccommodationStatusViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatAccommodationStatusViewModel>), typeof(StatAccommodationStatusService));

            container.RegisterType<IReadOnlyReportModel<SirdAssistancesForStudentViewModel>, ReadOnlyReportModel<SirdAssistancesForStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdAssistancesForStudentResource, SirdAssistancesForStudentResource>();
            container.RegisterType<ISirdAssistancesForStudentService, SirdAssistancesForStudentService>();
            container.RegisterType<SirdAssistancesForStudentResourceDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdAssistancesForStudentViewModel>), typeof(ReadOnlyAppReportService<SirdAssistancesForStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdAssistancesForStudentViewModel>), typeof(SirdAssistancesForStudentService));

            container.RegisterType<IReadOnlyReportModel<SirdAssistancesForStudentResourceViewModel>, ReadOnlyReportModel<SirdAssistancesForStudentResourceViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdAssistancesForStudent, SirdAssistancesForStudent>();
            container.RegisterType<ISirdAssistancesForStudentResourceService, SirdAssistancesForStudentResourceService>();
            container.RegisterType<SirdAssistancesForStudentDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdAssistancesForStudentResourceViewModel>), typeof(ReadOnlyAppReportService<SirdAssistancesForStudentResourceViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdAssistancesForStudentResourceViewModel>), typeof(SirdAssistancesForStudentResourceService));

            container.RegisterType<IReadOnlyReportModel<MoeTuitionsFeesWavierViewModel>, ReadOnlyReportModel<MoeTuitionsFeesWavierViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IMoeTuitionsFeesWavier, MoeTuitionsFeesWavier>();
            container.RegisterType<IMoeTuitionsFeesWavierService, MoeTuitionsFeesWavierService>();
            container.RegisterType<MoeTuitionsFeesWavierDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<MoeTuitionsFeesWavierViewModel>), typeof(ReadOnlyAppReportService<MoeTuitionsFeesWavierViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<MoeTuitionsFeesWavierViewModel>), typeof(MoeTuitionsFeesWavierService));

            container.RegisterType<IReadOnlyReportModel<SirdDirectorAndSupervisorListViewModel>, ReadOnlyReportModel<SirdDirectorAndSupervisorListViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdDirectorAndSupervisorList, SirdDirectorAndSupervisorList>();
            container.RegisterType<ISirdDirectorAndSupervisorListService, SirdDirectorAndSupervisorListService>();
            container.RegisterType<SirdDirectorAndSupervisorListDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdDirectorAndSupervisorListViewModel>), typeof(ReadOnlyAppReportService<SirdDirectorAndSupervisorListViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdDirectorAndSupervisorListViewModel>), typeof(SirdDirectorAndSupervisorListService));

            container.RegisterType<IReadOnlyReportModel<SirdIRWebsiteListViewModel>, ReadOnlyReportModel<SirdIRWebsiteListViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdIRWebsiteList, SirdIRWebsiteList>();
            container.RegisterType<ISirdIRWebsiteListService, SirdIRWebsiteListService>();
            container.RegisterType<SirdIRWebsiteListDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdIRWebsiteListViewModel>), typeof(ReadOnlyAppReportService<SirdIRWebsiteListViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdIRWebsiteListViewModel>), typeof(SirdIRWebsiteListService));

            container.RegisterType<IReadOnlyReportModel<SirdSchoolEstablishForeighnLanguageTeachingViewModel>, ReadOnlyReportModel<SirdSchoolEstablishForeighnLanguageTeachingViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdSchoolEstablishForeighnLanguageTeaching, SirdSchoolEstablishForeighnLanguageTeaching>();
            container.RegisterType<ISirdSchoolEstablishForeighnLanguageTeachingService, SirdSchoolEstablishForeighnLanguageTeachingService>();
            container.RegisterType<SirdSchoolEstablishForeighnLanguageTeachingDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdSchoolEstablishForeighnLanguageTeachingViewModel>), typeof(ReadOnlyAppReportService<SirdSchoolEstablishForeighnLanguageTeachingViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdSchoolEstablishForeighnLanguageTeachingViewModel>), typeof(SirdSchoolEstablishForeighnLanguageTeachingService));

            container.RegisterType<IReadOnlyReportModel<SirdMemberOfTheBoardRelativesByBloodViewModel>, ReadOnlyReportModel<SirdMemberOfTheBoardRelativesByBloodViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdMemberOfTheBoardRelativesByBlood, SirdMemberOfTheBoardRelativesByBlood>();
            container.RegisterType<ISirdMemberOfTheBoardRelativesByBloodService, SirdMemberOfTheBoardRelativesByBloodService>();
            container.RegisterType<SirdMemberOfTheBoardRelativesByBloodDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdMemberOfTheBoardRelativesByBloodViewModel>), typeof(ReadOnlyAppReportService<SirdMemberOfTheBoardRelativesByBloodViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdMemberOfTheBoardRelativesByBloodViewModel>), typeof(SirdMemberOfTheBoardRelativesByBloodService));

            container.RegisterType<IReadOnlyReportModel<SirdRegularAdjunctTeacherRatioViewModel>, ReadOnlyReportModel<SirdRegularAdjunctTeacherRatioViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdRegularAdjunctTeacherRatio, SirdRegularAdjunctTeacherRatio>();
            container.RegisterType<ISirdRegularAdjunctTeacherRatioService, SirdRegularAdjunctTeacherRatioService>();
            container.RegisterType<SirdRegularAdjunctTeacherRatioDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdRegularAdjunctTeacherRatioViewModel>), typeof(ReadOnlyAppReportService<SirdRegularAdjunctTeacherRatioViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdRegularAdjunctTeacherRatioViewModel>), typeof(SirdRegularAdjunctTeacherRatioService));

        }
    }
}
