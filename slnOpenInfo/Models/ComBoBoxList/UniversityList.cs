using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using OpenData.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace OpenData.Models.ComBoBoxList
{
    public class DropDownList
    {
        public static List<UniversityListViewModel> GetUniversityList()
        {
            var allowedUniversityType = new[] { "Reg", "Rel", "Tech" };
            List<UniversityListViewModel> universityList ;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from opendataStudent in db.SBRD_UNIVERSITY_MTL
                             where opendataStudent.ACTIVE.Equals("Y") && allowedUniversityType.Contains(opendataStudent.UNIVERSITY_TYPE) && opendataStudent.UNIVERSITY_STATE.Equals("Current")
                             select new UniversityListViewModel()
                             {
                                 UNIVERSITY_KEY= opendataStudent.UNIVERSITY_KEY,
                                 UNIVERSITY_ID = opendataStudent.STAT_UNIVERSITY_ID,
                                 UNIVERSITY_KIND = opendataStudent.BUILD_TYPE,
                                 UNIVERSITY_TYPE = opendataStudent.UNIVERSITY_TYPE == "Rel" ? "Reg" : opendataStudent.UNIVERSITY_TYPE,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_CHT_NAME,
                             }).OrderBy(x => x.UNIVERSITY_ID).AsNoTracking();
                universityList = query.ToList();
                db.Dispose();
            }
            return universityList;
        }

		/// <summary>
		/// 臨時用,因高雄三校合一會帶不出來 ,移掉高雄科大, 加入三校
		/// </summary>
		/// <returns></returns>
		public static List<UniversityListViewModel> TempGetUniversityList()
		{
			var allowedUniversityType = new[] { "Reg", "Rel", "Tech" };
			List<UniversityListViewModel> universityList;
			using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
			{
				var query = (from opendataStudent in db.SBRD_UNIVERSITY_MTL
							 where opendataStudent.ACTIVE.Equals("Y") && opendataStudent.UNIVERSITY_STATE.Equals("Current")
							 && !opendataStudent.UNIVERSITY_KEY.Equals("00001476A5D4") || opendataStudent.UNIVERSITY_GROUP_KEY.Equals("00001476A5D4")
							 select new UniversityListViewModel()
							 {
								 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
								 UNIVERSITY_ID = opendataStudent.STAT_UNIVERSITY_ID,
								 UNIVERSITY_KIND = opendataStudent.BUILD_TYPE,
								 UNIVERSITY_TYPE = opendataStudent.UNIVERSITY_TYPE == "Rel" ? "Reg" : opendataStudent.UNIVERSITY_TYPE,
								 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_CHT_NAME,								 
							 }).OrderBy(x => x.UNIVERSITY_ID).AsNoTracking();



				universityList = query.ToList();
				db.Dispose();
			}
			return universityList;
		}


		public static List<HeipEduSystemViewModel> GetHeipEduSystemList()
        {
            List<HeipEduSystemViewModel> HeipSystemList;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SYS_HEIP_EDU_SYSTEM"))
            {
                var query = (from opendataStudent in db.SYS_HEIP_EDU_SYSTEM
                             where opendataStudent.ACTIVE.Equals("Y")&& opendataStudent.HEIP_EDU_SYSTEM !="Other" 
							 && !(new string[] { "2TA","4TA"}.Contains(opendataStudent.HEIP_EDU_SYSTEM))
                             select new HeipEduSystemViewModel()
                             {
                                 HEIP_EDU_SYSTEM = opendataStudent.HEIP_EDU_SYSTEM,
                                 HEIP_EDU_SYSTEM_NAME = opendataStudent.HEIP_EDU_SYSTEM_NAME == "五專" ? "五專(含七)" : opendataStudent.HEIP_EDU_SYSTEM_NAME,
                                 LEVEL = opendataStudent.LEVEL,
                                 SORING_CODE = opendataStudent.SORTING_CODE.Value,
                             }).Distinct().OrderBy(x => x.SORING_CODE).AsNoTracking();
                HeipSystemList = query.ToList();
                db.Dispose();
            }
            return HeipSystemList;
        }

		public static List<HeipEduSystemViewModel> GetHeipEduSystemAllList()
		{
			List<HeipEduSystemViewModel> HeipSystemList;
			using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SYS_HEIP_EDU_SYSTEM"))
			{
                var query = (from opendataStudent in db.SYS_HEIP_EDU_SYSTEM
                             where opendataStudent.ACTIVE.Equals("Y") && opendataStudent.HEIP_EDU_SYSTEM != "Other"
                             select new HeipEduSystemViewModel()
                             {
                                 HEIP_EDU_SYSTEM = opendataStudent.HEIP_EDU_SYSTEM,
                                 HEIP_EDU_SYSTEM_NAME = opendataStudent.HEIP_EDU_SYSTEM_NAME == "五專" ? "五專(含七)" : opendataStudent.HEIP_EDU_SYSTEM_NAME,
								 LEVEL = opendataStudent.LEVEL,
								 SORING_CODE = opendataStudent.SORTING_CODE.Value,
							 }).Distinct().OrderBy(x => x.SORING_CODE).AsNoTracking();
				HeipSystemList = query.ToList();
				db.Dispose();
			}
			return HeipSystemList;
		}

	}
}