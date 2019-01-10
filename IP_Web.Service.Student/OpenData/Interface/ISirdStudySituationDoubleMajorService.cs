using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.Student.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Student.OpenData.Interface
{
    public interface ISirdStudySituationDoubleMajorService : IReadOnlyService<SirdStudySituationDoubleMajorViewModel, OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW>, IReportBaseSetting, IReportTourCard
    {
    }
}