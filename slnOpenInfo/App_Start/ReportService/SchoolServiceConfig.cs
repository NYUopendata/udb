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
    public class SchoolServiceConfig
    {
        public static void RegisterService(IUnityContainer container)
        {
            container.RegisterType<ISirdSchoolFeesChargesStandards, SirdSchoolFeesChargesStandards>();
            container.RegisterType<ISirdSchoolFeesChargesStandardsService, SirdSchoolFeesChargesStandardsService>();
            container.RegisterType<SirdSchoolFeesChargesStandardsDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdSchoolFeesChargesStandardsViewModel>), typeof(ReadOnlyAppReportService<SirdSchoolFeesChargesStandardsViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdSchoolFeesChargesStandardsViewModel>), typeof(SirdSchoolFeesChargesStandardsService));

            container.RegisterType<ISirdTuitionTollCollege, SirdTuitionTollCollege>();
            container.RegisterType<ISirdTuitionTollCollegeService, SirdTuitionTollCollegeService>();
            container.RegisterType<SirdTuitionTollCollegeDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdTuitionTollCollegeViewModel>), typeof(ReadOnlyAppReportService<SirdTuitionTollCollegeViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdTuitionTollCollegeViewModel>), typeof(SirdTuitionTollCollegeService));

            container.RegisterType<ISirdRequiredElectiveSubjectEarn, SirdRequiredElectiveSubjectEarn>();
            container.RegisterType<ISirdRequiredElectiveSubjectEarnService, SirdRequiredElectiveSubjectEarnService>();
            container.RegisterType<SirdRequiredElectiveSubjectEarnDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdRequiredElectiveSubjectEarnViewModel>), typeof(ReadOnlyAppReportService<SirdRequiredElectiveSubjectEarnViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdRequiredElectiveSubjectEarnViewModel>), typeof(SirdRequiredElectiveSubjectEarnService));

            container.RegisterType<ISirdGraduateEarn, SirdGraduateEarn>();
            container.RegisterType<ISirdGraduateEarnService, SirdGraduateEarnService>();
            container.RegisterType<SirdGraduateEarnDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdGraduateEarnViewModel>), typeof(ReadOnlyAppReportService<SirdGraduateEarnViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdGraduateEarnViewModel>), typeof(SirdGraduateEarnService));

            container.RegisterType<ISirdCoursesAndRatio, SirdCoursesAndRatio>();
            container.RegisterType<ISirdCoursesAndRatioService, SirdCoursesAndRatioService>();
            container.RegisterType<SirdCoursesAndRatioDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdCoursesAndRatioViewModel>), typeof(ReadOnlyAppReportService<SirdCoursesAndRatioViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdCoursesAndRatioViewModel>), typeof(SirdCoursesAndRatioService));

            container.RegisterType<IStatLibary, StatLibary>();
            container.RegisterType<IStatLibaryService, StatLibaryService>();
            container.RegisterType<StatLibaryDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatLibaryViewModel>), typeof(ReadOnlyAppReportService<StatLibaryViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatLibaryViewModel>), typeof(StatLibaryService));

            container.RegisterType<IStatLibaryBookInforMationFunding, StatLibaryBookInforMationFunding>();
            container.RegisterType<IStatLibaryBookInforMationFundingService, StatLibaryBookInforMationFundingService>();
            container.RegisterType<StatLibaryBookInforMationFundingDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatLibaryBookInforMationFundingViewModel>), typeof(ReadOnlyAppReportService<StatLibaryBookInforMationFundingViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatLibaryBookInforMationFundingViewModel>), typeof(StatLibaryBookInforMationFundingService));

            container.RegisterType<IStatSchoolBuildingsAndArea, StatSchoolBuildingsAndArea>();
            container.RegisterType<IStatSchoolBuildingsAndAreaService, StatSchoolBuildingsAndAreaService>();
            container.RegisterType<StatSchoolBuildingsAndAreaDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatSchoolBuildingsAndAreaViewModel>), typeof(ReadOnlyAppReportService<StatSchoolBuildingsAndAreaViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatSchoolBuildingsAndAreaViewModel>), typeof(StatSchoolBuildingsAndAreaService));

            container.RegisterType<IStatStudentDormitory, StatStudentDormitory>();
            container.RegisterType<IStatStudentDormitoryService, StatStudentDormitoryService>();
            container.RegisterType<StatStudentDormitoryDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatStudentDormitoryViewModel>), typeof(ReadOnlyAppReportService<StatStudentDormitoryViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatStudentDormitoryViewModel>), typeof(StatStudentDormitoryService));

            container.RegisterType<IStatAccommodationStatus, StatAccommodationStatus>();
            container.RegisterType<IStatAccommodationStatusService, StatAccommodationStatusService>();
            container.RegisterType<StatAccommodationStatusDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatAccommodationStatusViewModel>), typeof(ReadOnlyAppReportService<StatAccommodationStatusViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatAccommodationStatusViewModel>), typeof(StatAccommodationStatusService));

            container.RegisterType<ISirdAssistancesForStudentResource, SirdAssistancesForStudentResource>();
            container.RegisterType<ISirdAssistancesForStudentService, SirdAssistancesForStudentService>();
            container.RegisterType<SirdAssistancesForStudentResourceDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdAssistancesForStudentViewModel>), typeof(ReadOnlyAppReportService<SirdAssistancesForStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdAssistancesForStudentViewModel>), typeof(SirdAssistancesForStudentService));

            container.RegisterType<ISirdAssistancesForStudent, SirdAssistancesForStudent>();
            container.RegisterType<ISirdAssistancesForStudentResourceService, SirdAssistancesForStudentResourceService>();
            container.RegisterType<SirdAssistancesForStudentDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdAssistancesForStudentResourceViewModel>), typeof(ReadOnlyAppReportService<SirdAssistancesForStudentResourceViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdAssistancesForStudentResourceViewModel>), typeof(SirdAssistancesForStudentResourceService));

            container.RegisterType<IMoeTuitionsFeesWavier, MoeTuitionsFeesWavier>();
            container.RegisterType<IMoeTuitionsFeesWavierService, MoeTuitionsFeesWavierService>();
            container.RegisterType<MoeTuitionsFeesWavierDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<MoeTuitionsFeesWavierViewModel>), typeof(ReadOnlyAppReportService<MoeTuitionsFeesWavierViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<MoeTuitionsFeesWavierViewModel>), typeof(MoeTuitionsFeesWavierService));

            container.RegisterType<ISirdDirectorAndSupervisorList, SirdDirectorAndSupervisorList>();
            container.RegisterType<ISirdDirectorAndSupervisorListService, SirdDirectorAndSupervisorListService>();
            container.RegisterType<SirdDirectorAndSupervisorListDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdDirectorAndSupervisorListViewModel>), typeof(ReadOnlyAppReportService<SirdDirectorAndSupervisorListViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdDirectorAndSupervisorListViewModel>), typeof(SirdDirectorAndSupervisorListService));

            container.RegisterType<ISirdIRWebsiteList, SirdIRWebsiteList>();
            container.RegisterType<ISirdIRWebsiteListService, SirdIRWebsiteListService>();
            container.RegisterType<SirdIRWebsiteListDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdIRWebsiteListViewModel>), typeof(ReadOnlyAppReportService<SirdIRWebsiteListViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdIRWebsiteListViewModel>), typeof(SirdIRWebsiteListService));
        }
    }
}