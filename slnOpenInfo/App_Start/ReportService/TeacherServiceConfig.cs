using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Teacher.OpenData;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Domain.Teacher.ServiceLayer;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using IP_Web.Service.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Unity;

namespace OpenData.App_Start.ReportService
{
    public class TeacherServiceConfig
    {
        public static void RegisterService(IUnityContainer container)
        {
            container.RegisterType<IStatRegularTeacher, StatRegularTeacher>();
            container.RegisterType<IStatRegularTeacherService, StatRegularTeacherService>();
            container.RegisterType<StatRegularTeacherDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatRegularTeacherViewModel>), typeof(ReadOnlyAppReportService<StatRegularTeacherViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatRegularTeacherViewModel>), typeof(StatRegularTeacherService));

            container.RegisterType<IStatUniversityRegularTeacher, StatUniversityRegularTeacher>();
            container.RegisterType<IStatUniversityRegularTeacherService, StatUniversityRegularTeacherService>();
            container.RegisterType<StatUniversityRegularTeacherDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityRegularTeacherViewModel>), typeof(ReadOnlyAppReportService<StatUniversityRegularTeacherViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityRegularTeacherViewModel>), typeof(StatUniversityRegularTeacherService));

            container.RegisterType<IStatPartTimeTeacher, StatPartTimeTeacher>(TypeLifetime.Scoped);
            container.RegisterType<IStatPartTimeTeacherService, StatPartTimeTeacherService>();
            container.RegisterType<StatPartTimeDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatPartTimeTeacherViewModel>), typeof(ReadOnlyAppReportService<StatPartTimeTeacherViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatPartTimeTeacherViewModel>), typeof(StatPartTimeTeacherService));

            container.RegisterType<IStatUniversityPartTimeTeacher, StatUniversityPartTimeTeacher>();
            container.RegisterType<IStatUniversityPartTimeTeacherService, StatUniversityPartTimeTeacherService>();
            container.RegisterType<StatUniversityPartTimeTeacherDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityPartTimeTeacherViewModel>), typeof(ReadOnlyAppReportService<StatUniversityPartTimeTeacherViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityPartTimeTeacherViewModel>), typeof(StatUniversityPartTimeTeacherService));

            container.RegisterType<IStatForeignTeacher, StatForeignTeacher>();
            container.RegisterType<IStatForeignTeacherService, StatForeignTeacherService>();
            container.RegisterType<StatForeignTeacherDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatForeignTeacherViewModel>), typeof(ReadOnlyAppReportService<StatForeignTeacherViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatForeignTeacherViewModel>), typeof(StatForeignTeacherService));

            container.RegisterType<IStatForeignTeacherUniversity, StatForeignTeacherUniversity>();
            container.RegisterType<IStatForeignTeacherUniversityService, StatForeignTeacherUniversityService>();
            container.RegisterType<StatUniversityForeignTeacherDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatForeignTeacherUniversityViewModel>), typeof(ReadOnlyAppReportService<StatForeignTeacherUniversityViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatForeignTeacherUniversityViewModel>), typeof(StatForeignTeacherUniversityService));

            container.RegisterType<ISirdRegularTeacherClassHour, SirdRegularTeacherClassHour>();
            container.RegisterType<ISirdRegularTeacherClassHourService, SirdRegularTeacherClassHourService>();
            container.RegisterType<SirdRegularTeacherClassHourDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdRegularTeacherClassHourViewModel>), typeof(ReadOnlyAppReportService<SirdRegularTeacherClassHourViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdRegularTeacherClassHourViewModel>), typeof(SirdRegularTeacherClassHourService));

            container.RegisterType<ISirdUniversityRegularTeacherClassHour, SirdUniversityRegularTeacherClassHour>();
            container.RegisterType<ISirdUniversityRegularTeacherClassHourService, SirdUniversityRegularTeacherClassHourService>();
            container.RegisterType<SirdUniversityRegularTeacherClassHourDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityRegularTeacherClassHourViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityRegularTeacherClassHourViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityRegularTeacherClassHourViewModel>), typeof(SirdUniversityRegularTeacherClassHourService));

            container.RegisterType<IStatUniversityTeacherStudentRatio, StatUniversityTeacherStudentRatio>();
            container.RegisterType<IStatUniversityTeacherStudentRatioService, StatUniversityTeacherStudentRatioService>();
            container.RegisterType<StatUniversityTeacherStudentRatioDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityTeacherStudentRatioViewModel>), typeof(ReadOnlyAppReportService<StatUniversityTeacherStudentRatioViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityTeacherStudentRatioViewModel>), typeof(StatUniversityTeacherStudentRatioService));

            container.RegisterType<IStatUniversityRegularTeacherYearRatio, StatUniversityRegularTeacherYearRatio>();
            container.RegisterType<IStatUniversityRegularTeacherYearRatioService, StatUniversityRegularTeacherYearRatioService>();
            container.RegisterType<StatUniversityTeacherStudentRatioDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityRegularTeacherYearRatioViewModel>), typeof(ReadOnlyAppReportService<StatUniversityRegularTeacherYearRatioViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityRegularTeacherYearRatioViewModel>), typeof(StatUniversityRegularTeacherYearRatioService));

            container.RegisterType<ISirdUniversityFullTeacherLvUpAndRate, SirdUniversityFullTeacherLvUpAndRate>();
            container.RegisterType<ISirdUniversityFullTeacherLvUpAndRateService, SirdUniversityFullTeacherLvUpAndRateService>();
            container.RegisterType<SirdUniversityFullTeacherLvUpAndRateDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityFullTeacherLvUpAndRateViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityFullTeacherLvUpAndRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityFullTeacherLvUpAndRateViewModel>), typeof(SirdUniversityFullTeacherLvUpAndRateService));

            container.RegisterType<ISirdEmplotmentCounselor, SirdEmplotmentCounselor>();
            container.RegisterType<ISirdEmplotmentCounselorService, SirdEmplotmentCounselorService>();
            container.RegisterType<SirdEmplotmentCounselorDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdEmplotmentCounselorViewModel>), typeof(ReadOnlyAppReportService<SirdEmplotmentCounselorViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdEmplotmentCounselorViewModel>), typeof(SirdEmplotmentCounselorService));

            container.RegisterType<IMoePrivateUniversityInsideRegularTeacherPayAndRate, MoePrivateUniversityInsideRegularTeacherPayAndRate>();
            container.RegisterType<IMoePrivateUniversityInsideRegularTeacherPayAndRateService, MoePrivateUniversityInsideRegularTeacherPayAndRateService>();
            container.RegisterType<MoePrivateUniversityInsideRegularTeacherPayAndRateDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel>), typeof(ReadOnlyAppReportService<MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel>), typeof(MoePrivateUniversityInsideRegularTeacherPayAndRateService));

            container.RegisterType<IMoeUniversityOutsideRegularTeacherPayAndRate, MoeUniversityOutsideRegularTeacherPayAndRate>();
            container.RegisterType<IMoeUniversityOutsideRegularTeacherPayAndRateService, MoeUniversityOutsideRegularTeacherPayAndRateService>();
            container.RegisterType<MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<MoeUniversityOutsideRegularTeacherPayAndRateViewModel>), typeof(ReadOnlyAppReportService<MoeUniversityOutsideRegularTeacherPayAndRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<MoeUniversityOutsideRegularTeacherPayAndRateViewModel>), typeof(MoeUniversityOutsideRegularTeacherPayAndRateService));

            container.RegisterType<ISirdUniversityOutsideTeacherAndRate, SirdUniversityOutsideTeacherAndRate>();
            container.RegisterType<ISirdUniversityOutsideTeacherAndRateService, SirdUniversityOutsideTeacherAndRateService>();
            container.RegisterType<SirdUniversityOutsideTeacherAndRateDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityOutsideTeacherAndRateViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityOutsideTeacherAndRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityOutsideTeacherAndRateViewModel>), typeof(SirdUniversityOutsideTeacherAndRateService));

            container.RegisterType<ISirdUniversityUnqualifiedAcadDirector, SirdUniversityUnqualifiedAcadDirector>();
            container.RegisterType<ISirdUniversityUnqualifiedAcadDirectorService, SirdUniversityUnqualifiedAcadDirectorService>();
            container.RegisterType<SirdUniversityUnqualifiedAcadDirectorDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityUnqualifiedAcadDirectorViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityUnqualifiedAcadDirectorViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityUnqualifiedAcadDirectorViewModel>), typeof(SirdUniversityUnqualifiedAcadDirectorService));

            container.RegisterType<ISirdRegularResearchersService, SirdRegularResearchersService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdRegularResearchersViewModel>), typeof(ReadOnlyAppReportService<SirdRegularResearchersViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdRegularResearchersViewModel>), typeof(SirdRegularResearchersService));

            container.RegisterType<ISirdUniversityRegularResearchersService, SirdUniversityRegularResearchersService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityRegularResearchersViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityRegularResearchersViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityRegularResearchersViewModel>), typeof(SirdUniversityRegularResearchersService));
        }
    }
}