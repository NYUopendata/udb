using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherNotRehireReason.Entity;
using ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherReducingTeachingHours.Command;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherNotRehireReason.Command
{
    public class CreatePartTimeTeacherNotRehireReasonCommand
    {
        [Header("學年度")]
        public string Year { get; set; }
        [Header("學校代碼")]
        public string UniversityId { get; set; }
        [Header("僅規劃單一學期開課")]
        public string SingleSemester { get; set; }
        [Header("課程調整無開課需求")]
        public string NoCourseRequirement { get; set; }
        [Header("兼任教師專業與課程不符")]
        public string SpecialtyNotMatchCourse { get; set; }
        [Header("原開設課程改由專任教師授課")]
        public string ChangeToFullTimeTeaching { get; set; }
        [Header("原開設課程改由其他兼任教師授課")]
        public string ChangeToOtherPartTimeTeaching { get; set; }
        [Header("轉任校內專任教師")]
        public string TransferFullTime { get; set; }
        [Header("轉任校內其他職務")]
        public string TransferOther { get; set; }
        [Header("無繼續任教意願")]
        public string NoTeachingWill { get; set; }
        [Header("教學滿意度不佳")]
        public string SatisfactionNotGood { get; set; }
        [Header("因學生選課人數未達開課標準")]
        public string NotEnoughCourseStandard { get; set; }
        [Header("轉任其他學校(機關或組織)專任職務")]
        public string TransferToAdmin { get; set; }
        [Header("兼任教師本職機關未同意授課")]
        public string NotAgreeTeaching { get; set; }
        [Header("未能配合課程安排時間")]
        public string NoAvailableCourseTime { get; set; }
        [Header("兼任教師個人健康因素")]
        public string Health { get; set; }
        [Header("兼任教師個人生涯規劃")]
        public string Career { get; set; }
        [Header("經學校聘任程序審議後，未通過聘任")]
        public string NotPass { get; set; }
        [Header("死亡")]
        public string Death { get; set; }
        [Header("其他因素")]
        public string Other { get; set; }
    }

    public class CreatePartTimeTeacherNotRehireReasonCommandHandler: IEventHandler<CreatePartTimeTeacherNotRehireReasonCommand, PartTimeTeacherNotRehireReason>
    {
        private IUniversityQueryService _university;
        public CreatePartTimeTeacherNotRehireReasonCommandHandler(
            IUniversityQueryService university)
        {
            _university = university;
        }
        public PartTimeTeacherNotRehireReason Handle(CreatePartTimeTeacherNotRehireReasonCommand request)
        {
            var entity = PartTimeTeacherNotRehireReason.CreateNew(
                  AcademicYear.FromValue(request.Year)
                , UniversityInfo.FromString(request.UniversityId, _university));
            entity.AddReason(
              AttributeHelper.GetPropertyAttributeValue<CreatePartTimeTeacherNotRehireReasonCommand, string, HeaderAttribute, string>(prop => prop.SingleSemester, attr => attr.Header), request.SingleSemester);
            entity.AddReason(
         AttributeHelper.GetPropertyAttributeValue<CreatePartTimeTeacherNotRehireReasonCommand, string, HeaderAttribute, string>(prop => prop.NoCourseRequirement, attr => attr.Header), request.NoCourseRequirement);
            entity.AddReason(
         AttributeHelper.GetPropertyAttributeValue<CreatePartTimeTeacherNotRehireReasonCommand, string, HeaderAttribute, string>(prop => prop.SpecialtyNotMatchCourse, attr => attr.Header), request.SpecialtyNotMatchCourse);
            entity.AddReason(
         AttributeHelper.GetPropertyAttributeValue<CreatePartTimeTeacherNotRehireReasonCommand, string, HeaderAttribute, string>(prop => prop.ChangeToFullTimeTeaching, attr => attr.Header), request.ChangeToFullTimeTeaching);
            entity.AddReason(
    AttributeHelper.GetPropertyAttributeValue<CreatePartTimeTeacherNotRehireReasonCommand, string, HeaderAttribute, string>(prop => prop.ChangeToOtherPartTimeTeaching, attr => attr.Header), request.ChangeToOtherPartTimeTeaching);
            entity.AddReason(
         AttributeHelper.GetPropertyAttributeValue<CreatePartTimeTeacherNotRehireReasonCommand, string, HeaderAttribute, string>(prop => prop.TransferFullTime, attr => attr.Header), request.TransferFullTime);
            entity.AddReason(
         AttributeHelper.GetPropertyAttributeValue<CreatePartTimeTeacherNotRehireReasonCommand, string, HeaderAttribute, string>(prop => prop.TransferOther, attr => attr.Header), request.TransferOther);
            entity.AddReason(
         AttributeHelper.GetPropertyAttributeValue<CreatePartTimeTeacherNotRehireReasonCommand, string, HeaderAttribute, string>(prop => prop.NoTeachingWill, attr => attr.Header), request.NoTeachingWill);
            entity.AddReason(
         AttributeHelper.GetPropertyAttributeValue<CreatePartTimeTeacherNotRehireReasonCommand, string, HeaderAttribute, string>(prop => prop.SatisfactionNotGood, attr => attr.Header), request.SatisfactionNotGood);
            entity.AddReason(
         AttributeHelper.GetPropertyAttributeValue<CreatePartTimeTeacherNotRehireReasonCommand, string, HeaderAttribute, string>(prop => prop.NotEnoughCourseStandard, attr => attr.Header), request.NotEnoughCourseStandard);
            entity.AddReason(
        AttributeHelper.GetPropertyAttributeValue<CreatePartTimeTeacherNotRehireReasonCommand, string, HeaderAttribute, string>(prop => prop.TransferToAdmin, attr => attr.Header), request.TransferToAdmin);
            entity.AddReason(
        AttributeHelper.GetPropertyAttributeValue<CreatePartTimeTeacherNotRehireReasonCommand, string, HeaderAttribute, string>(prop => prop.NotAgreeTeaching, attr => attr.Header), request.NotAgreeTeaching);
            entity.AddReason(
        AttributeHelper.GetPropertyAttributeValue<CreatePartTimeTeacherNotRehireReasonCommand, string, HeaderAttribute, string>(prop => prop.NoAvailableCourseTime, attr => attr.Header), request.NoAvailableCourseTime);
            entity.AddReason(
        AttributeHelper.GetPropertyAttributeValue<CreatePartTimeTeacherNotRehireReasonCommand, string, HeaderAttribute, string>(prop => prop.Health, attr => attr.Header), request.Health);
            entity.AddReason(
        AttributeHelper.GetPropertyAttributeValue<CreatePartTimeTeacherNotRehireReasonCommand, string, HeaderAttribute, string>(prop => prop.Career, attr => attr.Header), request.Career);
            entity.AddReason(
        AttributeHelper.GetPropertyAttributeValue<CreatePartTimeTeacherNotRehireReasonCommand, string, HeaderAttribute, string>(prop => prop.NotPass, attr => attr.Header), request.NotPass);
            entity.AddReason(
       AttributeHelper.GetPropertyAttributeValue<CreatePartTimeTeacherNotRehireReasonCommand, string, HeaderAttribute, string>(prop => prop.Death, attr => attr.Header), request.Death);
            entity.AddReason(
       AttributeHelper.GetPropertyAttributeValue<CreatePartTimeTeacherNotRehireReasonCommand, string, HeaderAttribute, string>(prop => prop.Other, attr => attr.Header), request.Other);
            return entity;

        }
    }
}
