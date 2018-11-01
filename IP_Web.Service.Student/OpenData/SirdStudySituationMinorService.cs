using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Student.OpenData.Interface;
using IP_Web.Service.Student.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using IP_Web.ReportBase.MemoryCache;

namespace IP_Web.Service.Student.OpenData
{
    public class SirdStudySituationMinorService : ServiceBase<SirdStudySituationMinorViewModel, OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW, SirdStudySituationMinor>, ISirdStudySituationMinorService
    {
        public SirdStudySituationMinorService()
            : this(new SirdStudySituationMinor())
        {
        }

        public SirdStudySituationMinorService(SirdStudySituationMinor obj)
            : base(obj)
        { }

        public override IResult Validation(SirdStudySituationMinorViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdStudySituationMinorViewModel> ReadData(Expression<Func<OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdStudySituationMinorViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdStudySituationMinorStatisticsReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y")
                             select new SirdStudySituationMinorViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,
                                 SEMESTER = opendataStudent.SEMESTER,
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 ISCED_ID = opendataStudent.ISCED_ID,
                                 HEIP_SYSTEM_ID = opendataStudent.HEIP_SYSTEM_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 ISCED_NAME = opendataStudent.ISCED_NAME,
                                 HEIP_SYSTEM_NAME = opendataStudent.HEIP_SYSTEM_NAME,
                                 D_6_COUNT = opendataStudent.D_6_COUNT.Value,
                                 D_7_COUNT = opendataStudent.D_7_COUNT.Value,
                                 D_8_COUNT = opendataStudent.D_8_COUNT.Value,
                                 ACTIVE = opendataStudent.ACTIVE,
                                 SORTING_CODE = opendataStudent.SORTING_CODE.Value,
                             }).OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)
                             .ThenBy(x => x.SEMESTER)
                             .ThenBy(x => x.ISCED_ID)
                             .ThenBy(x => x.SORTING_CODE).AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<SirdStudySituationMinorViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdStudySituationMinorViewModel> GetAll(Expression<Func<OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdStudySituationMinorViewModel GetSingle(string pk)
        {
            SirdStudySituationMinorViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

        public int GetTourCardTotal(string UniversityKey, string IscedId, string EduSystemId)
        {
            IEnumerable<SirdStudySituationMinorViewModel> FilterCard = GetAll();
            if (UniversityKey != null && UniversityKey.Length > 0)
                FilterCard = FilterCard.Where(x => x.UNIVERSITY_KEY.Equals(UniversityKey));
            if (IscedId != null && IscedId.Length > 0 && IscedId != "N")
                FilterCard = FilterCard.Where(x => x.ISCED_ID.StartsWith(IscedId));
            if (EduSystemId != null && EduSystemId.Length > 0 && EduSystemId != "N")
                FilterCard = FilterCard.Where(x => EduSystemId.Contains(x.HEIP_SYSTEM_ID));
            var card = (from filterdata in FilterCard.Where(x => x.SEMESTER.Equals(2))
                        group filterdata by new { filterdata.YEAR, filterdata.UNIVERSITY_KEY, }
                        into TourCard
                        select new
                        {
                            Total = TourCard.Sum(x => x.D_6_COUNT),
                        }).SingleOrDefault();
            return card.Total;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}
	}
}