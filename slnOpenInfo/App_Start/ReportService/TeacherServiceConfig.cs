using IP_Web.Domain.Report.WebExtension;
using IP_Web.Domain.Report.WebExtension.Interface;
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
    public sealed class TeacherServiceConfig
    {
        public static void RegisterService(IUnityContainer container)
        {
            container.RegisterType<IReadOnlyReportModel<StatRegularTeacherViewModel>, ReadOnlyReportModel<StatRegularTeacherViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatRegularTeacher, StatRegularTeacher>();
            container.RegisterType<IStatRegularTeacherService, StatRegularTeacherService>();
            container.RegisterType<StatRegularTeacherDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatRegularTeacherViewModel>), typeof(ReadOnlyAppReportService<StatRegularTeacherViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatRegularTeacherViewModel>), typeof(StatRegularTeacherService));

            container.RegisterType<IReadOnlyReportModel<StatUniversityRegularTeacherPreparedByTotalViewModel>, ReadOnlyReportModel<StatUniversityRegularTeacherPreparedByTotalViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversityRegularTeacherPreparedByTotal, StatUniversityRegularTeacherPreparedByTotal>();
            container.RegisterType<IStatUniversityRegularTeacherPreparedByTotalService, StatUniversityRegularTeacherPreparedByTotalService>();
            container.RegisterType<StatUniversityRegularTeacherPreparedByTotalDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityRegularTeacherPreparedByTotalViewModel>), typeof(ReadOnlyAppReportService<StatUniversityRegularTeacherPreparedByTotalViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityRegularTeacherPreparedByTotalViewModel>), typeof(StatUniversityRegularTeacherPreparedByTotalService));

            container.RegisterType<IReadOnlyReportModel<StatUniversityRegularTeacherPreparedByAgeViewModel>, ReadOnlyReportModel<StatUniversityRegularTeacherPreparedByAgeViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversityRegularTeacherPreparedByAge, StatUniversityRegularTeacherPreparedByAge>();
            container.RegisterType<IStatUniversityRegularTeacherPreparedByAgeService, StatUniversityRegularTeacherPreparedByAgeService>();
            container.RegisterType<StatUniversityRegularTeacherPreparedByAgeDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityRegularTeacherPreparedByAgeViewModel>), typeof(ReadOnlyAppReportService<StatUniversityRegularTeacherPreparedByAgeViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityRegularTeacherPreparedByAgeViewModel>), typeof(StatUniversityRegularTeacherPreparedByAgeService));

            container.RegisterType<IReadOnlyReportModel<StatUniversityRegularTeacherPreparedByDegreeViewModel>, ReadOnlyReportModel<StatUniversityRegularTeacherPreparedByDegreeViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversityRegularTeacherPreparedByDegree, StatUniversityRegularTeacherPreparedByDegree>();
            container.RegisterType<IStatUniversityRegularTeacherPreparedByDegreeService, StatUniversityRegularTeacherPreparedByDegreeService>();
            container.RegisterType<StatUniversityRegularTeacherPreparedByDegreeDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityRegularTeacherPreparedByDegreeViewModel>), typeof(ReadOnlyAppReportService<StatUniversityRegularTeacherPreparedByDegreeViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityRegularTeacherPreparedByDegreeViewModel>), typeof(StatUniversityRegularTeacherPreparedByDegreeService));


            container.RegisterType<IReadOnlyReportModel<StatUniversityRegularTeacherViewModel>, ReadOnlyReportModel<StatUniversityRegularTeacherViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversityRegularTeacher, StatUniversityRegularTeacher>();
            container.RegisterType<IStatUniversityRegularTeacherService, StatUniversityRegularTeacherService>();
            container.RegisterType<StatUniversityRegularTeacherDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityRegularTeacherViewModel>), typeof(ReadOnlyAppReportService<StatUniversityRegularTeacherViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityRegularTeacherViewModel>), typeof(StatUniversityRegularTeacherService));

            container.RegisterType<IReadOnlyReportModel<StatPartTimeTeacherViewModel>, ReadOnlyReportModel<StatPartTimeTeacherViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatPartTimeTeacher, StatPartTimeTeacher>(TypeLifetime.Transient);
            container.RegisterType<IStatPartTimeTeacherService, StatPartTimeTeacherService>();
            container.RegisterType<StatPartTimeTeacherDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatPartTimeTeacherViewModel>), typeof(ReadOnlyAppReportService<StatPartTimeTeacherViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatPartTimeTeacherViewModel>), typeof(StatPartTimeTeacherService));

            container.RegisterType<IReadOnlyReportModel<StatUniversityPartTimeTeacherViewModel>, ReadOnlyReportModel<StatUniversityPartTimeTeacherViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversityPartTimeTeacher, StatUniversityPartTimeTeacher>();
            container.RegisterType<IStatUniversityPartTimeTeacherService, StatUniversityPartTimeTeacherService>();
            container.RegisterType<StatUniversityPartTimeTeacherDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityPartTimeTeacherViewModel>), typeof(ReadOnlyAppReportService<StatUniversityPartTimeTeacherViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityPartTimeTeacherViewModel>), typeof(StatUniversityPartTimeTeacherService));

            container.RegisterType<IReadOnlyReportModel<StatForeignTeacherViewModel>, ReadOnlyReportModel<StatForeignTeacherViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatForeignTeacher, StatForeignTeacher>();
            container.RegisterType<IStatForeignTeacherService, StatForeignTeacherService>();
            container.RegisterType<StatForeignTeacherDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatForeignTeacherViewModel>), typeof(ReadOnlyAppReportService<StatForeignTeacherViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatForeignTeacherViewModel>), typeof(StatForeignTeacherService));

            container.RegisterType<IReadOnlyReportModel<StatForeignTeacherUniversityViewModel>, ReadOnlyReportModel<StatForeignTeacherUniversityViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatForeignTeacherUniversity, StatForeignTeacherUniversity>();
            container.RegisterType<IStatForeignTeacherUniversityService, StatForeignTeacherUniversityService>();
            container.RegisterType<StatForeignTeacherUniversityDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatForeignTeacherUniversityViewModel>), typeof(ReadOnlyAppReportService<StatForeignTeacherUniversityViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatForeignTeacherUniversityViewModel>), typeof(StatForeignTeacherUniversityService));

            container.RegisterType<IReadOnlyReportModel<SirdRegularTeacherClassHourViewModel>, ReadOnlyReportModel<SirdRegularTeacherClassHourViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdRegularTeacherClassHour, SirdRegularTeacherClassHour>();
            container.RegisterType<ISirdRegularTeacherClassHourService, SirdRegularTeacherClassHourService>();
            container.RegisterType<SirdRegularTeacherClassHourDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdRegularTeacherClassHourViewModel>), typeof(ReadOnlyAppReportService<SirdRegularTeacherClassHourViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdRegularTeacherClassHourViewModel>), typeof(SirdRegularTeacherClassHourService));

            container.RegisterType<IReadOnlyReportModel<SirdUniversityRegularTeacherClassHourViewModel>, ReadOnlyReportModel<SirdUniversityRegularTeacherClassHourViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityRegularTeacherClassHour, SirdUniversityRegularTeacherClassHour>();
            container.RegisterType<ISirdUniversityRegularTeacherClassHourService, SirdUniversityRegularTeacherClassHourService>();
            container.RegisterType<SirdUniversityRegularTeacherClassHourDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityRegularTeacherClassHourViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityRegularTeacherClassHourViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityRegularTeacherClassHourViewModel>), typeof(SirdUniversityRegularTeacherClassHourService));

            container.RegisterType<IReadOnlyReportModel<StatUniversityTeacherStudentRatioViewModel>, ReadOnlyReportModel<StatUniversityTeacherStudentRatioViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversityTeacherStudentRatio, StatUniversityTeacherStudentRatio>();
            container.RegisterType<IStatUniversityTeacherStudentRatioService, StatUniversityTeacherStudentRatioService>();
            container.RegisterType<StatUniversityTeacherStudentRatioDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityTeacherStudentRatioViewModel>), typeof(ReadOnlyAppReportService<StatUniversityTeacherStudentRatioViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityTeacherStudentRatioViewModel>), typeof(StatUniversityTeacherStudentRatioService));

            container.RegisterType<IReadOnlyReportModel<StatUniversityRegularTeacherYearRatioViewModel>, ReadOnlyReportModel<StatUniversityRegularTeacherYearRatioViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversityRegularTeacherYearRatio, StatUniversityRegularTeacherYearRatio>();
            container.RegisterType<IStatUniversityRegularTeacherYearRatioService, StatUniversityRegularTeacherYearRatioService>();
            container.RegisterType<StatUniversityTeacherStudentRatioDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityRegularTeacherYearRatioViewModel>), typeof(ReadOnlyAppReportService<StatUniversityRegularTeacherYearRatioViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityRegularTeacherYearRatioViewModel>), typeof(StatUniversityRegularTeacherYearRatioService));

            container.RegisterType<IReadOnlyReportModel<SirdUniversityFullTeacherLvUpAndRateViewModel>, ReadOnlyReportModel<SirdUniversityFullTeacherLvUpAndRateViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityFullTeacherLvUpAndRate, SirdUniversityFullTeacherLvUpAndRate>();
            container.RegisterType<ISirdUniversityFullTeacherLvUpAndRateService, SirdUniversityFullTeacherLvUpAndRateService>();
            container.RegisterType<SirdUniversityFullTeacherLvUpAndRateDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityFullTeacherLvUpAndRateViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityFullTeacherLvUpAndRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityFullTeacherLvUpAndRateViewModel>), typeof(SirdUniversityFullTeacherLvUpAndRateService));

            container.RegisterType<IReadOnlyReportModel<SirdEmplotmentCounselorViewModel>, ReadOnlyReportModel<SirdEmplotmentCounselorViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdEmplotmentCounselor, SirdEmplotmentCounselor>();
            container.RegisterType<ISirdEmplotmentCounselorService, SirdEmplotmentCounselorService>();
            container.RegisterType<SirdEmplotmentCounselorDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdEmplotmentCounselorViewModel>), typeof(ReadOnlyAppReportService<SirdEmplotmentCounselorViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdEmplotmentCounselorViewModel>), typeof(SirdEmplotmentCounselorService));

            container.RegisterType<IReadOnlyReportModel<SirdEmplotmentCounselor_NewViewModel>, ReadOnlyReportModel<SirdEmplotmentCounselor_NewViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdEmplotmentCounselor_New, SirdEmplotmentCounselor_New>();
            container.RegisterType<ISirdEmplotmentCounselor_NewService, SirdEmplotmentCounselor_NewService>();
            container.RegisterType<SirdEmplotmentCounselor_NewDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdEmplotmentCounselor_NewViewModel>), typeof(ReadOnlyAppReportService<SirdEmplotmentCounselor_NewViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdEmplotmentCounselor_NewViewModel>), typeof(SirdEmplotmentCounselor_NewService));

            container.RegisterType<IReadOnlyReportModel<MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel>, ReadOnlyReportModel<MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IMoePrivateUniversityInsideRegularTeacherPayAndRate, MoePrivateUniversityInsideRegularTeacherPayAndRate>();
            container.RegisterType<IMoePrivateUniversityInsideRegularTeacherPayAndRateService, MoePrivateUniversityInsideRegularTeacherPayAndRateService>();
            container.RegisterType<MoePrivateUniversityInsideRegularTeacherPayAndRateDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel>), typeof(ReadOnlyAppReportService<MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel>), typeof(MoePrivateUniversityInsideRegularTeacherPayAndRateService));

            container.RegisterType<IReadOnlyReportModel<MoeUniversityOutsideRegularTeacherPayAndRateViewModel>, ReadOnlyReportModel<MoeUniversityOutsideRegularTeacherPayAndRateViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IMoeUniversityOutsideRegularTeacherPayAndRate, MoeUniversityOutsideRegularTeacherPayAndRate>();
            container.RegisterType<IMoeUniversityOutsideRegularTeacherPayAndRateService, MoeUniversityOutsideRegularTeacherPayAndRateService>();
            container.RegisterType<MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<MoeUniversityOutsideRegularTeacherPayAndRateViewModel>), typeof(ReadOnlyAppReportService<MoeUniversityOutsideRegularTeacherPayAndRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<MoeUniversityOutsideRegularTeacherPayAndRateViewModel>), typeof(MoeUniversityOutsideRegularTeacherPayAndRateService));

            container.RegisterType<IReadOnlyReportModel<SirdUniversityOutsideTeacherAndRateViewModel>, ReadOnlyReportModel<SirdUniversityOutsideTeacherAndRateViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityOutsideTeacherAndRate, SirdUniversityOutsideTeacherAndRate>();
            container.RegisterType<ISirdUniversityOutsideTeacherAndRateService, SirdUniversityOutsideTeacherAndRateService>();
            container.RegisterType<SirdUniversityOutsideTeacherAndRateDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityOutsideTeacherAndRateViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityOutsideTeacherAndRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityOutsideTeacherAndRateViewModel>), typeof(SirdUniversityOutsideTeacherAndRateService));


            container.RegisterType<IReadOnlyReportModel<SirdUniversityNonRegularOutsideTeacherAndRateViewModel>, ReadOnlyReportModel<SirdUniversityNonRegularOutsideTeacherAndRateViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityNonRegularOutsideTeacherAndRate, SirdUniversityNonRegularOutsideTeacherAndRate>();
            container.RegisterType<ISirdUniversityNonRegularOutsideTeacherAndRateService, SirdUniversityNonRegularOutsideTeacherAndRateService>();
            container.RegisterType<SirdUniversityNonRegularOutsideTeacherAndRateDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityNonRegularOutsideTeacherAndRateViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityNonRegularOutsideTeacherAndRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityNonRegularOutsideTeacherAndRateViewModel>), typeof(SirdUniversityNonRegularOutsideTeacherAndRateService));


            container.RegisterType<IReadOnlyReportModel<SirdUniversityUnqualifiedAcadDirectorViewModel>, ReadOnlyReportModel<SirdUniversityUnqualifiedAcadDirectorViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityUnqualifiedAcadDirector, SirdUniversityUnqualifiedAcadDirector>();
            container.RegisterType<ISirdUniversityUnqualifiedAcadDirectorService, SirdUniversityUnqualifiedAcadDirectorService>();
            container.RegisterType<SirdUniversityUnqualifiedAcadDirectorDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityUnqualifiedAcadDirectorViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityUnqualifiedAcadDirectorViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityUnqualifiedAcadDirectorViewModel>), typeof(SirdUniversityUnqualifiedAcadDirectorService));

            container.RegisterType<IReadOnlyReportModel<SirdRegularResearchersViewModel>, ReadOnlyReportModel<SirdRegularResearchersViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdRegularResearchersService, SirdRegularResearchersService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdRegularResearchersViewModel>), typeof(ReadOnlyAppReportService<SirdRegularResearchersViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdRegularResearchersViewModel>), typeof(SirdRegularResearchersService));

            container.RegisterType<IReadOnlyReportModel<SirdUniversityRegularResearchersViewModel>, ReadOnlyReportModel<SirdUniversityRegularResearchersViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityRegularResearchersService, SirdUniversityRegularResearchersService>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityRegularResearchersViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityRegularResearchersViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityRegularResearchersViewModel>), typeof(SirdUniversityRegularResearchersService));

            container.RegisterType<IReadOnlyReportModel<SirdFullTeacherArrearsViewModel>, ReadOnlyReportModel<SirdFullTeacherArrearsViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdFullTeacherArrears, SirdFullTeacherArrears>();
            container.RegisterType<ISirdFullTeacherArrearsService, SirdFullTeacherArrearsService>();
            container.RegisterType<SirdFullTeacherArrearsDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdFullTeacherArrearsViewModel>), typeof(ReadOnlyAppReportService<SirdFullTeacherArrearsViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdFullTeacherArrearsViewModel>), typeof(SirdFullTeacherArrearsService));

            container.RegisterType<IReadOnlyReportModel<StatUniversityPartTimeTeacherHourlyFeeViewModel>, ReadOnlyReportModel<StatUniversityPartTimeTeacherHourlyFeeViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversityPartTimeTeacherHourlyFee, StatUniversityPartTimeTeacherHourlyFee>();
            container.RegisterType<IStatUniversityPartTimeTeacherHourlyFeeService, StatUniversityPartTimeTeacherHourlyFeeService>();
            container.RegisterType<StatUniversityPartTimeTeacherHourlyFeeDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityPartTimeTeacherHourlyFeeViewModel>), typeof(ReadOnlyAppReportService<StatUniversityPartTimeTeacherHourlyFeeViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityPartTimeTeacherHourlyFeeViewModel>), typeof(StatUniversityPartTimeTeacherHourlyFeeService));

            container.RegisterType<IReadOnlyReportModel<SirdUniversityAdjunctTeacherAppointedReasonsViewModel>, ReadOnlyReportModel<SirdUniversityAdjunctTeacherAppointedReasonsViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityAdjunctTeacherAppointedReasons, SirdUniversityAdjunctTeacherAppointedReasons>();
            container.RegisterType<ISirdUniversityAdjunctTeacherAppointedReasonsService, SirdUniversityAdjunctTeacherAppointedReasonsService>();
            container.RegisterType<SirdUniversityAdjunctTeacherAppointedReasonsDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityAdjunctTeacherAppointedReasonsViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityAdjunctTeacherAppointedReasonsViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityAdjunctTeacherAppointedReasonsViewModel>), typeof(SirdUniversityAdjunctTeacherAppointedReasonsService));

            container.RegisterType<IReadOnlyReportModel<SirdUniversityAdjunctTeacherNotRenewingReasonsViewModel>, ReadOnlyReportModel<SirdUniversityAdjunctTeacherNotRenewingReasonsViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityAdjunctTeacherNotRenewingReasons, SirdUniversityAdjunctTeacherNotRenewingReasons>();
            container.RegisterType<ISirdUniversityAdjunctTeacherNotRenewingReasonsService, SirdUniversityAdjunctTeacherNotRenewingReasonsService>();
            container.RegisterType<SirdUniversityAdjunctTeacherNotRenewingReasonsDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityAdjunctTeacherNotRenewingReasonsViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityAdjunctTeacherNotRenewingReasonsViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityAdjunctTeacherNotRenewingReasonsViewModel>), typeof(SirdUniversityAdjunctTeacherNotRenewingReasonsService));


            container.RegisterType<IReadOnlyReportModel<SirdUniversityRetirePrivateSchoolViewModel>, ReadOnlyReportModel<SirdUniversityRetirePrivateSchoolViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityRetirePrivateSchool, SirdUniversityRetirePrivateSchool>();
            container.RegisterType<ISirdUniversityRetirePrivateSchoolService, SirdUniversityRetirePrivateSchoolService>();
            container.RegisterType<SirdUniversityRetirePrivateSchoolDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityRetirePrivateSchoolViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityRetirePrivateSchoolViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityRetirePrivateSchoolViewModel>), typeof(SirdUniversityRetirePrivateSchoolService));
 
              container.RegisterType<IReadOnlyReportModel<SirdUniversityPartTimeTeacherEmploymentSituationViewModel>, ReadOnlyReportModel<SirdUniversityPartTimeTeacherEmploymentSituationViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityPartTimeTeacherEmploymentSituation, SirdUniversityPartTimeTeacherEmploymentSituation>();
            container.RegisterType<ISirdUniversityPartTimeTeacherEmploymentSituationService, SirdUniversityPartTimeTeacherEmploymentSituationService>();
            container.RegisterType<SirdUniversityPartTimeTeacherEmploymentSituationDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityPartTimeTeacherEmploymentSituationViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityPartTimeTeacherEmploymentSituationViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityPartTimeTeacherEmploymentSituationViewModel>), typeof(SirdUniversityPartTimeTeacherEmploymentSituationService));      
        
              container.RegisterType<IReadOnlyReportModel<SirdUniversityPartTimeTeacherNotRehireReasonsViewModel>, ReadOnlyReportModel<SirdUniversityPartTimeTeacherNotRehireReasonsViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityPartTimeTeacherNotRehireReasons, SirdUniversityPartTimeTeacherNotRehireReasons>();
            container.RegisterType<ISirdUniversityPartTimeTeacherNotRehireReasonsService, SirdUniversityPartTimeTeacherNotRehireReasonsService>();
            container.RegisterType<SirdUniversityPartTimeTeacherNotRehireReasonsDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityPartTimeTeacherNotRehireReasonsViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityPartTimeTeacherNotRehireReasonsViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityPartTimeTeacherNotRehireReasonsViewModel>), typeof(SirdUniversityPartTimeTeacherNotRehireReasonsService));



            container.RegisterType<IReadOnlyReportModel<SirdActualTeachingMoreThanBasicTeachHoursViewModel>, ReadOnlyReportModel<SirdActualTeachingMoreThanBasicTeachHoursViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdActualTeachingMoreThanBasicTeachHours, SirdActualTeachingMoreThanBasicTeachHours>();
            container.RegisterType<ISirdActualTeachingMoreThanBasicTeachHoursService, SirdActualTeachingMoreThanBasicTeachHoursService>();
            container.RegisterType<SirdActualTeachingMoreThanBasicTeachHoursDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdActualTeachingMoreThanBasicTeachHoursViewModel>), typeof(ReadOnlyAppReportService<SirdActualTeachingMoreThanBasicTeachHoursViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdActualTeachingMoreThanBasicTeachHoursViewModel>), typeof(SirdActualTeachingMoreThanBasicTeachHoursService));

            container.RegisterType<IReadOnlyReportModel<SirdUniversityActualTeachingMoreThanBasicTeachHoursViewModel>, ReadOnlyReportModel<SirdUniversityActualTeachingMoreThanBasicTeachHoursViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityActualTeachingMoreThanBasicTeachHours, SirdUniversityActualTeachingMoreThanBasicTeachHours>();
            container.RegisterType<ISirdUniversityActualTeachingMoreThanBasicTeachHoursService, SirdUniversityActualTeachingMoreThanBasicTeachHoursService>();
            container.RegisterType<SirdUniversityActualTeachingMoreThanBasicTeachHoursDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityActualTeachingMoreThanBasicTeachHoursViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityActualTeachingMoreThanBasicTeachHoursViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityActualTeachingMoreThanBasicTeachHoursViewModel>), typeof(SirdUniversityActualTeachingMoreThanBasicTeachHoursService));

            container.RegisterType<IReadOnlyReportModel<SirdReduceTeachingHoursViewModel>, ReadOnlyReportModel<SirdReduceTeachingHoursViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdReduceTeachingHours, SirdReduceTeachingHours>();
            container.RegisterType<ISirdReduceTeachingHoursService, SirdReduceTeachingHoursService>();
            container.RegisterType<SirdReduceTeachingHoursDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdReduceTeachingHoursViewModel>), typeof(ReadOnlyAppReportService<SirdReduceTeachingHoursViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdReduceTeachingHoursViewModel>), typeof(SirdReduceTeachingHoursService));

            container.RegisterType<IReadOnlyReportModel<SirdUniversityReduceTeachingHoursViewModel>, ReadOnlyReportModel<SirdUniversityReduceTeachingHoursViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityReduceTeachingHours, SirdUniversityReduceTeachingHours>();
            container.RegisterType<ISirdUniversityReduceTeachingHoursService, SirdUniversityReduceTeachingHoursService>();
            container.RegisterType<SirdUniversityReduceTeachingHoursDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityReduceTeachingHoursViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityReduceTeachingHoursViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityReduceTeachingHoursViewModel>), typeof(SirdUniversityReduceTeachingHoursService));


            container.RegisterType<IReadOnlyReportModel<SirdUniversityPaymentOfAcademicViewModel>, ReadOnlyReportModel<SirdUniversityPaymentOfAcademicViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityPaymentOfAcademic, SirdUniversityPaymentOfAcademic>();
            container.RegisterType<ISirdUniversityPaymentOfAcademicService, SirdUniversityPaymentOfAcademicService>();
            container.RegisterType<SirdUniversityPaymentOfAcademicDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityPaymentOfAcademicViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityPaymentOfAcademicViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityPaymentOfAcademicViewModel>), typeof(SirdUniversityPaymentOfAcademicService));

            container.RegisterType<IReadOnlyReportModel<SirdUniversityBasicTeachHoursViewModel>, ReadOnlyReportModel<SirdUniversityBasicTeachHoursViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityBasicTeachHours, SirdUniversityBasicTeachHours>();
            container.RegisterType<ISirdUniversityBasicTeachHoursService, SirdUniversityBasicTeachHoursService>();
            container.RegisterType<SirdUniversityBasicTeachHoursDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityBasicTeachHoursViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityBasicTeachHoursViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityBasicTeachHoursViewModel>), typeof(SirdUniversityBasicTeachHoursService));

            //----------111/12/01新表冊:教18.私立學校積欠教師薪資情形-以「校」統計(每年10月)(111.12首次公布)--------//
            container.RegisterType<IReadOnlyReportModel<SirdPrivateUniversityBackPayViewModel>, ReadOnlyReportModel<SirdPrivateUniversityBackPayViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdPrivateUniversityBackPay, SirdPrivateUniversityBackPay>();
            container.RegisterType<ISirdPrivateUniversityBackPayService, SirdPrivateUniversityBackPayService>();
            container.RegisterType<SirdPrivateUniversityBackPayDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdPrivateUniversityBackPayViewModel>), typeof(ReadOnlyAppReportService<SirdPrivateUniversityBackPayViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdPrivateUniversityBackPayViewModel>), typeof(SirdPrivateUniversityBackPayService));


            //----------112/11/06新表冊:教11.編制外專任教師數及其比率(112年度) --------//
            container.RegisterType<IReadOnlyReportModel<SirdUniversityOutsideTeacherAndRate_NewViewModel>, ReadOnlyReportModel<SirdUniversityOutsideTeacherAndRate_NewViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityOutsideTeacherAndRate_New, SirdUniversityOutsideTeacherAndRate_New>();
            container.RegisterType<ISirdUniversityOutsideTeacherAndRate_NewService, SirdUniversityOutsideTeacherAndRate_NewService>();
            container.RegisterType<SirdUniversityOutsideTeacherAndRate_NewDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityOutsideTeacherAndRate_NewViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityOutsideTeacherAndRate_NewViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityOutsideTeacherAndRate_NewViewModel>), typeof(SirdUniversityOutsideTeacherAndRate_NewService));

        }
    }
}
