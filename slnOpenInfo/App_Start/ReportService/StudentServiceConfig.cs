using IP_Web.Domain.Report.WebExtension;
using IP_Web.Domain.Report.WebExtension.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using IP_Web.Service.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Unity;

namespace OpenData.App_Start.ReportService
{
    public sealed class StudentServiceConfig
    {
        public static void RegisterService(IUnityContainer container)
        {
            container.RegisterType<IReadOnlyReportModel<StatStudentViewModel>, ReadOnlyReportModel<StatStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatStudent, StatStudent>(TypeLifetime.Transient);
            container.RegisterType<IStatStudentService, StatStudentService>(TypeLifetime.Transient);
            container.RegisterType<StatStudentDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatStudentViewModel>), typeof(ReadOnlyAppReportService<StatStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatStudentViewModel>), typeof(StatStudentService));

            container.RegisterType<IReadOnlyReportModel<StatUniversityStudentViewModel>, ReadOnlyReportModel<StatUniversityStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversityStudent, StatUniversityStudent>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversityStudentService, StatUniversityStudentService>();
            container.RegisterType<StatUniversityStudentDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityStudentViewModel>), typeof(ReadOnlyAppReportService<StatUniversityStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityStudentViewModel>), typeof(StatUniversityStudentService));

            container.RegisterType<IReadOnlyReportModel<StatGraduateStudentViewModel>, ReadOnlyReportModel<StatGraduateStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatGraduateStudent, StatGraduateStudent>(TypeLifetime.Transient);
            container.RegisterType<IStatGraduateStudentService, StatGraduateStudentService>();
            container.RegisterType<StatGraduateStudentDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatGraduateStudentViewModel>), typeof(ReadOnlyAppReportService<StatGraduateStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatGraduateStudentViewModel>), typeof(StatGraduateStudentService));

            container.RegisterType<IReadOnlyReportModel<StatUniversityGraduateStudentViewModel>, ReadOnlyReportModel<StatUniversityGraduateStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversityGraduateStudent, StatUniversityGraduateStudent>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversityGraduateStudentService, StatUniversityGraduateStudentService>();
            container.RegisterType<StatUniversityGraduateStudentDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityGraduateStudentViewModel>), typeof(ReadOnlyAppReportService<StatUniversityGraduateStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityGraduateStudentViewModel>), typeof(StatUniversityGraduateStudentService));

            container.RegisterType<IReadOnlyReportModel<StatForeignStudentViewModel>, ReadOnlyReportModel<StatForeignStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatForeignStudent, StatForeignStudent>();
            container.RegisterType<IStatForeignStudentService, StatForeignStudentService>();
            container.RegisterType<StatForeignStudentDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatForeignStudentViewModel>), typeof(ReadOnlyAppReportService<StatForeignStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatForeignStudentViewModel>), typeof(StatForeignStudentService));

            container.RegisterType<IReadOnlyReportModel<StatOutlandStudentViewModel>, ReadOnlyReportModel<StatOutlandStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatOutlandStudent, StatOutlandStudent>();
            container.RegisterType<IStatOutlandStudentService, StatOutlandStudentService>();
            container.RegisterType<StatOutlandStudentDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatOutlandStudentViewModel>), typeof(ReadOnlyAppReportService<StatOutlandStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatOutlandStudentViewModel>), typeof(StatOutlandStudentService));

            container.RegisterType<IReadOnlyReportModel<StatStudentOverseasHKViewModel>, ReadOnlyReportModel<StatStudentOverseasHKViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatStudentOverseasHK, StatStudentOverseasHK>();
            container.RegisterType<IStatStudentOverseasHKService, StatStudentOverseasHKService>();
            container.RegisterType<StatStudentOverseasHKDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatStudentOverseasHKViewModel>), typeof(ReadOnlyAppReportService<StatStudentOverseasHKViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatStudentOverseasHKViewModel>), typeof(StatStudentOverseasHKService));

            container.RegisterType<IReadOnlyReportModel<StatStudentChinaViewModel>, ReadOnlyReportModel<StatStudentChinaViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatStudentChina, StatStudentChina>();
            container.RegisterType<IStatStudentChinaService, StatStudentChinaService>();
            container.RegisterType<StatStudentChinaDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatStudentChinaViewModel>), typeof(ReadOnlyAppReportService<StatStudentChinaViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatStudentChinaViewModel>), typeof(StatStudentChinaService));

            container.RegisterType<IReadOnlyReportModel<StatForeignGraduateStudentViewModel>, ReadOnlyReportModel<StatForeignGraduateStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatForeignGraduateStudent, StatForeignGraduateStudent>();
            container.RegisterType<IStatForeignGraduateStudentService, StatForeignGraduateStudentService>();
            container.RegisterType<StatForeignGraduateStudentDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatForeignGraduateStudentViewModel>), typeof(ReadOnlyAppReportService<StatForeignGraduateStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatForeignGraduateStudentViewModel>), typeof(StatForeignGraduateStudentService));

            //108 
            container.RegisterType<IReadOnlyReportModel<StatForeignGraduateStudentViewModel>, ReadOnlyReportModel<StatForeignGraduateStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatForeignGraduateStudent108, StatForeignGraduateStudent108>();
            container.RegisterType<IStatForeignGraduateStudent108Service, StatForeignGraduateStudent108Service>();
            container.RegisterType<StatForeignGraduateStudent108DefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatForeignGraduateStudentViewModel>), typeof(ReadOnlyAppReportService<StatForeignGraduateStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatForeignGraduateStudentViewModel>), typeof(StatForeignGraduateStudent108Service));


            container.RegisterType<IReadOnlyReportModel<StatUniversityForeignGraduateStudentViewModel>, ReadOnlyReportModel<StatUniversityForeignGraduateStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversityForeignGraduateStudent, StatUniversityForeignGraduateStudent>();
            container.RegisterType<IStatUniversityForeignGraduateStudentService, StatUniversityForeignGraduateStudentService>();
            container.RegisterType<StatUniversityForeignGraduateStudentDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityForeignGraduateStudentViewModel>), typeof(ReadOnlyAppReportService<StatUniversityForeignGraduateStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityForeignGraduateStudentViewModel>), typeof(StatUniversityForeignGraduateStudentService));

            //108
            container.RegisterType<IReadOnlyReportModel<StatUniversityForeignGraduateStudentViewModel>, ReadOnlyReportModel<StatUniversityForeignGraduateStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversityForeignGraduateStudent108, StatUniversityForeignGraduateStudent108>();
            container.RegisterType<IStatUniversityForeignGraduateStudent108Service, StatUniversityForeignGraduateStudent108Service>();
            container.RegisterType<StatUniversityForeignGraduateStudent108DefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityForeignGraduateStudentViewModel>), typeof(ReadOnlyAppReportService<StatUniversityForeignGraduateStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityForeignGraduateStudentViewModel>), typeof(StatUniversityForeignGraduateStudent108Service));


            container.RegisterType<IReadOnlyReportModel<SirdProlongedStudyStudentViewModel>, ReadOnlyReportModel<SirdProlongedStudyStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdProlongedStudyStudent, SirdProlongedStudyStudent>();
            container.RegisterType<ISirdProlongedStudyStudentService, SirdProlongedStudyStudentService>();
            container.RegisterType<SirdProlongedStudyStudentDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<SirdProlongedStudyStudentViewModel>), typeof(ReadOnlyAppReportService<SirdProlongedStudyStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdProlongedStudyStudentViewModel>), typeof(SirdProlongedStudyStudentService));

            container.RegisterType<IReadOnlyReportModel<SirdContinuingEducationAndExchangeStudentViewModel>, ReadOnlyReportModel<SirdContinuingEducationAndExchangeStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdContinuingEducationAndExchangeStudent, SirdContinuingEducationAndExchangeStudent>();
            container.RegisterType<ISirdContinuingEducationAndExchangeStudentService, SirdContinuingEducationAndExchangeStudentService>();
            container.RegisterType<SirdContinuingEducationAndExchangeStudentDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<SirdContinuingEducationAndExchangeStudentViewModel>), typeof(ReadOnlyAppReportService<SirdContinuingEducationAndExchangeStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdContinuingEducationAndExchangeStudentViewModel>), typeof(SirdContinuingEducationAndExchangeStudentService));

            //108
            container.RegisterType<IReadOnlyReportModel<SirdContinuingEducationAndExchangeStudentViewModel>, ReadOnlyReportModel<SirdContinuingEducationAndExchangeStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdContinuingEducationAndExchangeStudent108, SirdContinuingEducationAndExchangeStudent108>();
            container.RegisterType<ISirdContinuingEducationAndExchangeStudent108Service, SirdContinuingEducationAndExchangeStudent108Service>();
            container.RegisterType<SirdContinuingEducationAndExchangeStudent108DefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<SirdContinuingEducationAndExchangeStudentViewModel>), typeof(ReadOnlyAppReportService<SirdContinuingEducationAndExchangeStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdContinuingEducationAndExchangeStudentViewModel>), typeof(SirdContinuingEducationAndExchangeStudent108Service));


            container.RegisterType<IReadOnlyReportModel<SirdStudySituationInterscholasticViewModel>, ReadOnlyReportModel<SirdStudySituationInterscholasticViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdStudySituationInterscholastic, SirdStudySituationInterscholastic>();
            container.RegisterType<ISirdStudySituationInterscholasticService, SirdStudySituationInterscholasticService>();
            container.RegisterType<SirdStudySituationInterscholasticDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<SirdStudySituationInterscholasticViewModel>), typeof(ReadOnlyAppReportService<SirdStudySituationInterscholasticViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdStudySituationInterscholasticViewModel>), typeof(SirdStudySituationInterscholasticService));

            container.RegisterType<IReadOnlyReportModel<SirdStudySituationMinorViewModel>, ReadOnlyReportModel<SirdStudySituationMinorViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdStudySituationMinor, SirdStudySituationMinor>();
            container.RegisterType<ISirdStudySituationMinorService, SirdStudySituationMinorService>();
            container.RegisterType<SirdStudySituationMinorDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<SirdStudySituationMinorViewModel>), typeof(ReadOnlyAppReportService<SirdStudySituationMinorViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdStudySituationMinorViewModel>), typeof(SirdStudySituationMinorService));

            container.RegisterType<IReadOnlyReportModel<SirdStudySituationDoubleMajorViewModel>, ReadOnlyReportModel<SirdStudySituationDoubleMajorViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdStudySituationDoubleMajor, SirdStudySituationDoubleMajor>();
            container.RegisterType<ISirdStudySituationDoubleMajorService, SirdStudySituationDoubleMajorService>();
            container.RegisterType<SirdStudySituationDoubleMajorDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<SirdStudySituationDoubleMajorViewModel>), typeof(ReadOnlyAppReportService<SirdStudySituationDoubleMajorViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdStudySituationDoubleMajorViewModel>), typeof(SirdStudySituationDoubleMajorService));

            container.RegisterType<IReadOnlyReportModel<SirdJointDualDegreeCaseViewModel>, ReadOnlyReportModel<SirdJointDualDegreeCaseViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdJointDualDegreeCase, SirdJointDualDegreeCase>();
            container.RegisterType<ISirdJointDualDegreeCaseService, SirdJointDualDegreeCaseService>();
            container.RegisterType<SirdJointDualDegreeCaseDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<SirdJointDualDegreeCaseViewModel>), typeof(ReadOnlyAppReportService<SirdJointDualDegreeCaseViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdJointDualDegreeCaseViewModel>), typeof(SirdJointDualDegreeCaseService));

            //108
            container.RegisterType<IReadOnlyReportModel<SirdJointDualDegreeCaseViewModel>, ReadOnlyReportModel<SirdJointDualDegreeCaseViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdJointDualDegreeCase108, SirdJointDualDegreeCase108>();
            container.RegisterType<ISirdJointDualDegreeCase108Service, SirdJointDualDegreeCase108Service>();
            container.RegisterType<SirdJointDualDegreeCase108DefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<SirdJointDualDegreeCaseViewModel>), typeof(ReadOnlyAppReportService<SirdJointDualDegreeCaseViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdJointDualDegreeCaseViewModel>), typeof(SirdJointDualDegreeCase108Service));


            container.RegisterType<IReadOnlyReportModel<SirdJointDualDegreeStudentViewModel>, ReadOnlyReportModel<SirdJointDualDegreeStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdJointDualDegreeStudent, SirdJointDualDegreeStudent>();
            container.RegisterType<ISirdJointDualDegreeStudentService, SirdJointDualDegreeStudentService>();
            container.RegisterType<SirdJointDualDegreeStudentDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<SirdJointDualDegreeStudentViewModel>), typeof(ReadOnlyAppReportService<SirdJointDualDegreeStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdJointDualDegreeStudentViewModel>), typeof(SirdJointDualDegreeStudentService));

            //108
            container.RegisterType<IReadOnlyReportModel<SirdJointDualDegreeStudentViewModel>, ReadOnlyReportModel<SirdJointDualDegreeStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdJointDualDegreeStudent108, SirdJointDualDegreeStudent108>();
            container.RegisterType<ISirdJointDualDegreeStudent108Service, SirdJointDualDegreeStudent108Service>();
            container.RegisterType<SirdJointDualDegreeStudent108DefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<SirdJointDualDegreeStudentViewModel>), typeof(ReadOnlyAppReportService<SirdJointDualDegreeStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdJointDualDegreeStudentViewModel>), typeof(SirdJointDualDegreeStudent108Service));


            container.RegisterType<IReadOnlyReportModel<SirdJointDualTransnationalDegreeViewModel>, ReadOnlyReportModel<SirdJointDualTransnationalDegreeViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdJointDualTransnationalDegree, SirdJointDualTransnationalDegree>();
            container.RegisterType<ISirdJointDualTransnationalDegreeService, SirdJointDualTransnationalDegreeService>();
            container.RegisterType<SirdJointDualTransnationalDegreeDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<SirdJointDualTransnationalDegreeViewModel>), typeof(ReadOnlyAppReportService<SirdJointDualTransnationalDegreeViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdJointDualTransnationalDegreeViewModel>), typeof(SirdJointDualTransnationalDegreeService));

            //108
            container.RegisterType<IReadOnlyReportModel<SirdJointDualTransnationalDegree108ViewModel>, ReadOnlyReportModel<SirdJointDualTransnationalDegree108ViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdJointDualTransnationalDegree108, SirdJointDualTransnationalDegree108>();
            container.RegisterType<ISirdJointDualTransnationalDegree108Service, SirdJointDualTransnationalDegree108Service>();
            container.RegisterType<SirdJointDualTransnationalDegree108DefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<SirdJointDualTransnationalDegree108ViewModel>), typeof(ReadOnlyAppReportService<SirdJointDualTransnationalDegree108ViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdJointDualTransnationalDegree108ViewModel>), typeof(SirdJointDualTransnationalDegree108Service));


            container.RegisterType<IReadOnlyReportModel<StatDepartmentRegistrationRateViewModel>, ReadOnlyReportModel<StatDepartmentRegistrationRateViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatDepartmentRegistrationRate, StatDepartmentRegistrationRate>();
            container.RegisterType<IStatDepartmentRegistrationRateService, StatDepartmentRegistrationRateService>();
            container.RegisterType<StatDepartmentRegistrationRateDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatDepartmentRegistrationRateViewModel>), typeof(ReadOnlyAppReportService<StatDepartmentRegistrationRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatDepartmentRegistrationRateViewModel>), typeof(StatDepartmentRegistrationRateService));

            container.RegisterType<IReadOnlyReportModel<StatSystemRegistrationRateViewModel>, ReadOnlyReportModel<StatSystemRegistrationRateViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatSystemRegistrationRate, StatSystemRegistrationRate>();
            container.RegisterType<IStatSystemRegistrationRateService, StatSystemRegistrationRateService>();
            container.RegisterType<StatSystemRegistrationRateDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatSystemRegistrationRateViewModel>), typeof(ReadOnlyAppReportService<StatSystemRegistrationRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatSystemRegistrationRateViewModel>), typeof(StatSystemRegistrationRateService));

            container.RegisterType<IReadOnlyReportModel<StatUniversityRegistrationRateViewModel>, ReadOnlyReportModel<StatUniversityRegistrationRateViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversityRegistrationRate, StatUniversityRegistrationRate>();
            container.RegisterType<IStatUniversityRegistrationRateService, StatUniversityRegistrationRateService>();
            container.RegisterType<StatUniversityRegistrationRateDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityRegistrationRateViewModel>), typeof(ReadOnlyAppReportService<StatUniversityRegistrationRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityRegistrationRateViewModel>), typeof(StatUniversityRegistrationRateService));

            container.RegisterType<IReadOnlyReportModel<StatSuspendStudentViewModel>, ReadOnlyReportModel<StatSuspendStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatSuspendStudent, StatSuspendStudent>();
            container.RegisterType<IStatSuspendStudentService, StatSuspendStudentService>();
            container.RegisterType<StatSuspendStudentDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatSuspendStudentViewModel>), typeof(ReadOnlyAppReportService<StatSuspendStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatSuspendStudentViewModel>), typeof(StatSuspendStudentService));

            container.RegisterType<IReadOnlyReportModel<StatUniversitySuspendStudentViewModel>, ReadOnlyReportModel<StatUniversitySuspendStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversitySuspendStudent, StatUniversitySuspendStudent>();
            container.RegisterType<IStatUniversitySuspendStudentService, StatUniversitySuspendStudentService>();
            container.RegisterType<StatUniversitySuspendStudentDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversitySuspendStudentViewModel>), typeof(ReadOnlyAppReportService<StatUniversitySuspendStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversitySuspendStudentViewModel>), typeof(StatUniversitySuspendStudentService));

            container.RegisterType<IReadOnlyReportModel<StatDropOutStudentViewModel>, ReadOnlyReportModel<StatDropOutStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatDropOutStudent, StatDropOutStudent>();
            container.RegisterType<IStatDropOutStudentService, StatDropOutStudentService>();
            container.RegisterType<StatDropOutStudentDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatDropOutStudentViewModel>), typeof(ReadOnlyAppReportService<StatDropOutStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatDropOutStudentViewModel>), typeof(StatDropOutStudentService));

            container.RegisterType<IReadOnlyReportModel<StatUniversityDropOutStudentViewModel>, ReadOnlyReportModel<StatUniversityDropOutStudentViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversityDropOutStudent, StatUniversityDropOutStudent>();
            container.RegisterType<IStatUniversityDropOutStudentService, StatUniversityDropOutStudentService>();
            container.RegisterType<StatUniversityDropOutStudentDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityDropOutStudentViewModel>), typeof(ReadOnlyAppReportService<StatUniversityDropOutStudentViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityDropOutStudentViewModel>), typeof(StatUniversityDropOutStudentService));

            container.RegisterType<IReadOnlyReportModel<SirdParticipationViewModel>, ReadOnlyReportModel<SirdParticipationViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdParticipation, SirdParticipation>();
            container.RegisterType<ISirdParticipationService, SirdParticipationService>();
            container.RegisterType<SirdParticipationDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<SirdParticipationViewModel>), typeof(ReadOnlyAppReportService<SirdParticipationViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdParticipationViewModel>), typeof(SirdParticipationService));

            container.RegisterType<IReadOnlyReportModel<SirdUniversityParticipationViewModel>, ReadOnlyReportModel<SirdUniversityParticipationViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityParticipation, SirdUniversityParticipation>();
            container.RegisterType<ISirdUniversityParticipationService, SirdUniversityParticipationService>();
            container.RegisterType<SirdUniversityParticipationDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityParticipationViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityParticipationViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityParticipationViewModel>), typeof(SirdUniversityParticipationService));

            container.RegisterType<IReadOnlyReportModel<StudbUniversityStudentSchoolAttendanceRateViewModel>, ReadOnlyReportModel<StudbUniversityStudentSchoolAttendanceRateViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStudbUniversityStudentSchoolAttendanceRate, StudbUniversityStudentSchoolAttendanceRate>();
            container.RegisterType<IStudbUniversityStudentSchoolAttendanceRateService, StudbUniversityStudentSchoolAttendanceRateService>();
            container.RegisterType<StudbUniversityStudentSchoolAttendanceRateDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StudbUniversityStudentSchoolAttendanceRateViewModel>), typeof(ReadOnlyAppReportService<StudbUniversityStudentSchoolAttendanceRateViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StudbUniversityStudentSchoolAttendanceRateViewModel>), typeof(StudbUniversityStudentSchoolAttendanceRateService));

            container.RegisterType<IReadOnlyReportModel<SirdCollegeGrandPeopleViewModel>, ReadOnlyReportModel<SirdCollegeGrandPeopleViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdCollegeGrandPeople, SirdCollegeGrandPeople>();
            container.RegisterType<ISirdCollegeGrandPeopleService, SirdCollegeGrandPeopleService>();
            container.RegisterType<SirdCollegeGrandPeopleDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdCollegeGrandPeopleViewModel>), typeof(ReadOnlyAppReportService<SirdCollegeGrandPeopleViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdCollegeGrandPeopleViewModel>), typeof(SirdCollegeGrandPeopleService));

            container.RegisterType<IReadOnlyReportModel<StudbChineseDegreeSuspensionStatusViewModel>, ReadOnlyReportModel<StudbChineseDegreeSuspensionStatusViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStudbChineseDegreeSuspensionStatus, StudbChineseDegreeSuspensionStatus>();
            container.RegisterType<IStudbChineseDegreeSuspensionStatusService, StudbChineseDegreeSuspensionStatusService>();
            container.RegisterType<StudbChineseDegreeSuspensionStatusDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StudbChineseDegreeSuspensionStatusViewModel>), typeof(ReadOnlyAppReportService<StudbChineseDegreeSuspensionStatusViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StudbChineseDegreeSuspensionStatusViewModel>), typeof(StudbChineseDegreeSuspensionStatusService));

            container.RegisterType<IReadOnlyReportModel<StudbChineseDegreeDropOutStatusViewModel>, ReadOnlyReportModel<StudbChineseDegreeDropOutStatusViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStudbChineseDegreeDropOutStatus, StudbChineseDegreeDropOutStatus>();
            container.RegisterType<IStudbChineseDegreeDropOutStatusService, StudbChineseDegreeDropOutStatusService>();
            container.RegisterType<StudbChineseDegreeDropOutStatusDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StudbChineseDegreeDropOutStatusViewModel>), typeof(ReadOnlyAppReportService<StudbChineseDegreeDropOutStatusViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StudbChineseDegreeDropOutStatusViewModel>), typeof(StudbChineseDegreeDropOutStatusService));

            container.RegisterType<IReadOnlyReportModel<StatForeignStudentGroupByIdentityViewModel>, ReadOnlyReportModel<StatForeignStudentGroupByIdentityViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatForeignStudentGroupByIdentity, StatForeignStudentGroupByIdentity>();
            container.RegisterType<IStatForeignStudentGroupByIdentityService, StatForeignStudentGroupByIdentityService>();
            container.RegisterType<StatForeignStudentGroupByIdentityDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<StatForeignStudentGroupByIdentityViewModel>), typeof(ReadOnlyAppReportService<StatForeignStudentGroupByIdentityViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatForeignStudentGroupByIdentityViewModel>), typeof(StatForeignStudentGroupByIdentityService));

            container.RegisterType<IReadOnlyReportModel<SirdGraudatedMasterAndDoctorateThesisViewModel>, ReadOnlyReportModel<SirdGraudatedMasterAndDoctorateThesisViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdGraudatedMasterAndDoctorateThesis, SirdGraudatedMasterAndDoctorateThesis>();
            container.RegisterType<ISirdGraudatedMasterAndDoctorateThesisService, SirdGraudatedMasterAndDoctorateThesisService>();
            container.RegisterType<SirdGraudatedMasterAndDoctorateThesisDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdGraudatedMasterAndDoctorateThesisViewModel>), typeof(ReadOnlyAppReportService<SirdGraudatedMasterAndDoctorateThesisViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdGraudatedMasterAndDoctorateThesisViewModel>), typeof(SirdGraudatedMasterAndDoctorateThesisService));

            container.RegisterType<IReadOnlyReportModel<SirdUniversityGraudatedMasterAndDoctorateThesisViewModel>, ReadOnlyReportModel<SirdUniversityGraudatedMasterAndDoctorateThesisViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityGraudatedMasterAndDoctorateThesis, SirdUniversityGraudatedMasterAndDoctorateThesis>();
            container.RegisterType<ISirdUniversityGraudatedMasterAndDoctorateThesisService, SirdUniversityGraudatedMasterAndDoctorateThesisService>();
            container.RegisterType<SirdUniversityGraudatedMasterAndDoctorateThesisDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityGraudatedMasterAndDoctorateThesisViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityGraudatedMasterAndDoctorateThesisViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityGraudatedMasterAndDoctorateThesisViewModel>), typeof(SirdUniversityGraudatedMasterAndDoctorateThesisService));

            container.RegisterType<IReadOnlyReportModel<SirdUniversityAdjunctAssistantViewModel>, ReadOnlyReportModel<SirdUniversityAdjunctAssistantViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityAdjunctAssistant, SirdUniversityAdjunctAssistant>();
            container.RegisterType<ISirdUniversityAdjunctAssistantService, SirdUniversityAdjunctAssistantService>();
            container.RegisterType<SirdUniversityAdjunctAssistantDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityAdjunctAssistantViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityAdjunctAssistantViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityAdjunctAssistantViewModel>), typeof(SirdUniversityAdjunctAssistantService));

            container.RegisterType<IReadOnlyReportModel<SirdUniversityPartTimeStipendSituationViewModel>, ReadOnlyReportModel<SirdUniversityPartTimeStipendSituationViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityPartTimeStipendSituation, SirdUniversityPartTimeStipendSituation>();
            container.RegisterType<ISirdUniversityPartTimeStipendSituationService, SirdUniversityPartTimeStipendSituationService>();
            container.RegisterType<SirdUniversityPartTimeStipendSituationDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityPartTimeStipendSituationViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityPartTimeStipendSituationViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityPartTimeStipendSituationViewModel>), typeof(SirdUniversityPartTimeStipendSituationService));

            container.RegisterType<IReadOnlyReportModel<SirdUniversityAdjunctAssistantPaymentAmountViewModel>, ReadOnlyReportModel<SirdUniversityAdjunctAssistantPaymentAmountViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdUniversityAdjunctAssistantPaymentAmount, SirdUniversityAdjunctAssistantPaymentAmount>();
            container.RegisterType<ISirdUniversityAdjunctAssistantPaymentAmountService, SirdUniversityAdjunctAssistantPaymentAmountService>();
            container.RegisterType<SirdUniversityAdjunctAssistantPaymentAmountDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdUniversityAdjunctAssistantPaymentAmountViewModel>), typeof(ReadOnlyAppReportService<SirdUniversityAdjunctAssistantPaymentAmountViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdUniversityAdjunctAssistantPaymentAmountViewModel>), typeof(SirdUniversityAdjunctAssistantPaymentAmountService));

            container.RegisterType<IReadOnlyReportModel<SirdInternshipSituationViewModel>, ReadOnlyReportModel<SirdInternshipSituationViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdInternshipSituation, SirdInternshipSituation>();
            container.RegisterType<ISirdInternshipSituationService, SirdInternshipSituationService>();
            container.RegisterType<SirdInternshipSituationDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdInternshipSituationViewModel>), typeof(ReadOnlyAppReportService<SirdInternshipSituationViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdInternshipSituationViewModel>), typeof(SirdInternshipSituationService));

            container.RegisterType<IReadOnlyReportModel<SirdInternshipRightsProtectionViewModel>, ReadOnlyReportModel<SirdInternshipRightsProtectionViewModel>>(TypeLifetime.Transient);
            container.RegisterType<ISirdInternshipRightsProtection, SirdInternshipRightsProtection>();
            container.RegisterType<ISirdInternshipRightsProtectionService, SirdInternshipRightsProtectionService>();
            container.RegisterType<SirdInternshipRightsProtectionDefinitionCollection>();
            container.RegisterType(typeof(IReadOnlyAppService<SirdInternshipRightsProtectionViewModel>), typeof(ReadOnlyAppReportService<SirdInternshipRightsProtectionViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<SirdInternshipRightsProtectionViewModel>), typeof(SirdInternshipRightsProtectionService));

 
        
        /* 112新表    2023/10/23 */
            container.RegisterType<IReadOnlyReportModel<StatSuspendStudent_NewViewModel>, ReadOnlyReportModel<StatSuspendStudent_NewViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatSuspendStudent_New, StatSuspendStudent_New>();
            container.RegisterType<IStatSuspendStudent_NewService, StatSuspendStudent_NewService>();
            container.RegisterType<StatSuspendStudent_NewDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatSuspendStudent_NewViewModel>), typeof(ReadOnlyAppReportService<StatSuspendStudent_NewViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatSuspendStudent_NewViewModel>), typeof(StatSuspendStudent_NewService));

            container.RegisterType<IReadOnlyReportModel<StatUniversitySuspendStudent_NewViewModel>, ReadOnlyReportModel<StatUniversitySuspendStudent_NewViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversitySuspendStudent_New, StatUniversitySuspendStudent_New>();
            container.RegisterType<IStatUniversitySuspendStudent_NewService, StatUniversitySuspendStudent_NewService>();
            container.RegisterType<StatUniversitySuspendStudent_NewDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversitySuspendStudent_NewViewModel>), typeof(ReadOnlyAppReportService<StatUniversitySuspendStudent_NewViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversitySuspendStudent_NewViewModel>), typeof(StatUniversitySuspendStudent_NewService));

            container.RegisterType<IReadOnlyReportModel<StatDropOutStudent_NewViewModel>, ReadOnlyReportModel<StatDropOutStudent_NewViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatDropOutStudent_New, StatDropOutStudent_New>();
            container.RegisterType<IStatDropOutStudent_NewService, StatDropOutStudent_NewService>();
            container.RegisterType<StatDropOutStudent_NewDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatDropOutStudent_NewViewModel>), typeof(ReadOnlyAppReportService<StatDropOutStudent_NewViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatDropOutStudent_NewViewModel>), typeof(StatDropOutStudent_NewService));


            container.RegisterType<IReadOnlyReportModel<StatUniversityDropOutStudent_NewViewModel>, ReadOnlyReportModel<StatUniversityDropOutStudent_NewViewModel>>(TypeLifetime.Transient);
            container.RegisterType<IStatUniversityDropOutStudent_New, StatUniversityDropOutStudent_New>();
            container.RegisterType<IStatUniversityDropOutStudent_NewService, StatUniversityDropOutStudent_NewService>();
            container.RegisterType<StatUniversityDropOutStudent_NewDefinitionCollection>(TypeLifetime.Singleton);
            container.RegisterType(typeof(IReadOnlyAppService<StatUniversityDropOutStudent_NewViewModel>), typeof(ReadOnlyAppReportService<StatUniversityDropOutStudent_NewViewModel>));
            container.RegisterType(typeof(IReadOnlyReportService<StatUniversityDropOutStudent_NewViewModel>), typeof(StatUniversityDropOutStudent_NewService));

        }
    }
}

