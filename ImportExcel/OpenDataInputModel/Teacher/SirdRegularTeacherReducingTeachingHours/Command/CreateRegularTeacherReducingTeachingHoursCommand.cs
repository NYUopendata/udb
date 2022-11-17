using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherReducingTeachingHours.Entity;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherReducingTeachingHours.Command
{
    public class CreateRegularTeacherReducingTeachingHoursCommand
    {
        [Header("學年度")]
        public string Year { get; set; }
        [Header("學期")]
        public string Semester { get; set; }
        [Header("學校代碼")]
        public string UniversityId { get; set; }
        [Header("學系代碼")]
        public string IcsedId { get; set; }
        [Header("學系名稱")]
        public string DepartmentName { get; set; }
        [Header("聘書職級")]
        public string ContractRank { get; set; }
        [Header("兼任行政職或執行專案計畫")]
        public string PartTimeAdmin { get; set; }
        [Header("論文指導教授")]
        public string Advisor { get; set; }
        [Header("教學、研究、服務績效卓著者")]
        public string TeachingExcellence { get; set; }
        [Header("新進或擔任客、講座")]
        public string NewOrSeminar { get; set; }
        [Header("課程安排因素")]
        public string Course { get; set; }
        [Header("申請休假、進修或研究等")]
        public string Vacation { get; set; }
        [Header("借調或合聘教師")]
        public string Seconded { get; set; }
        [Header("其他")]
        public string Other { get; set; }
    }

    public static class AttributeHelper
    {
        public static TValue GetPropertyAttributeValue<T, TOut, TAttribute, TValue>(
            Expression<Func<T, TOut>> propertyExpression,
            Func<TAttribute, TValue> valueSelector)
            where TAttribute : Attribute
        {
            var expression = (MemberExpression)propertyExpression.Body;
            var propertyInfo = (PropertyInfo)expression.Member;
            var attr = propertyInfo.GetCustomAttributes(typeof(TAttribute), true).FirstOrDefault() as TAttribute;
            return attr != null ? valueSelector(attr) : default(TValue);
        }
    }

    public class CreateRegularTeacherReducingTeachingHoursCommandHandler
      : IEventHandler<CreateRegularTeacherReducingTeachingHoursCommand, RegularTeacherReducingTeachingHours>
    {
        private IUniversityQueryService _university;
        private IPeriodQueryService _period;
        public CreateRegularTeacherReducingTeachingHoursCommandHandler(
            IUniversityQueryService university,
            IPeriodQueryService period)
        {
            _university = university;
            _period = period;
        }
        public RegularTeacherReducingTeachingHours Handle(CreateRegularTeacherReducingTeachingHoursCommand request)
        {
            var entity = RegularTeacherReducingTeachingHours.CreateNew(
                  Period.FromString(request.Year,request.Semester,_period)
                , UniversityInfo.FromString(request.UniversityId, _university)
                , AcademicDepartment.FromString(request.IcsedId,request.DepartmentName)
                , ContractRank.FromValue(request.ContractRank));
            entity.AddReason(
                AttributeHelper.GetPropertyAttributeValue<CreateRegularTeacherReducingTeachingHoursCommand, string, HeaderAttribute, string>(prop => prop.PartTimeAdmin, attr => attr.Header)
                , request.PartTimeAdmin);
            entity.AddReason(
                AttributeHelper.GetPropertyAttributeValue<CreateRegularTeacherReducingTeachingHoursCommand, string, HeaderAttribute, string>(prop => prop.Advisor, attr => attr.Header)
                , request.Advisor);
            entity.AddReason(AttributeHelper.GetPropertyAttributeValue<CreateRegularTeacherReducingTeachingHoursCommand, string, HeaderAttribute, string>(prop => prop.TeachingExcellence, attr => attr.Header)
                , request.TeachingExcellence);
            entity.AddReason(AttributeHelper.GetPropertyAttributeValue<CreateRegularTeacherReducingTeachingHoursCommand, string, HeaderAttribute, string>(prop => prop.NewOrSeminar, attr => attr.Header)
                , request.NewOrSeminar);
            entity.AddReason(AttributeHelper.GetPropertyAttributeValue<CreateRegularTeacherReducingTeachingHoursCommand, string, HeaderAttribute, string>(prop => prop.Course, attr => attr.Header)
                , request.Course);
            entity.AddReason(AttributeHelper.GetPropertyAttributeValue<CreateRegularTeacherReducingTeachingHoursCommand, string, HeaderAttribute, string>(prop => prop.Vacation, attr => attr.Header)
                , request.Vacation);
            entity.AddReason(AttributeHelper.GetPropertyAttributeValue<CreateRegularTeacherReducingTeachingHoursCommand, string, HeaderAttribute, string>(prop => prop.Seconded, attr => attr.Header)
                , request.Seconded);
            entity.AddReason(AttributeHelper.GetPropertyAttributeValue<CreateRegularTeacherReducingTeachingHoursCommand, string, HeaderAttribute, string>(prop => prop.Other, attr => attr.Header)
                , request.Other);
           
            return entity;

        }
    }
}
