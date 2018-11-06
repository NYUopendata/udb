using AutoMapper;
using ImportExcel.OpenDataInputModel.Teacher;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Mapping
{
    public class SirdRegularTeacherPromotionStatisticsProfile : Profile
    {
        public SirdRegularTeacherPromotionStatisticsProfile()
        {
            IMappingExpression<DataRow, SirdRegularTeacherPromotionStatistics> mappingExpression;
            mappingExpression = CreateMap<DataRow, SirdRegularTeacherPromotionStatistics>();
            mappingExpression.ForMember(d => d.TeacherPromotionKey, o => o.MapFrom(s => s["TEACHER_PROMOTION_KEY"]));
            mappingExpression.ForMember(d => d.TeacherPromotionSerialKey, o => o.MapFrom(s => s["TEACHER_PROMOTION_SERIAL_KEY"]));
            mappingExpression.ForMember(d => d.Year, o => o.MapFrom(s => s["YEAR"]));
            mappingExpression.ForMember(d => d.DataSource, o => o.MapFrom(s => s["DATA_SOURCE"]));
            mappingExpression.ForMember(d => d.UniversityKey, o => o.MapFrom(s => s["UNIVERSITY_KEY"]));
            mappingExpression.ForMember(d => d.MoeAuthorize, o => o.MapFrom(s => s["MOE_AUTHORIZE"]));
        }
    }
}