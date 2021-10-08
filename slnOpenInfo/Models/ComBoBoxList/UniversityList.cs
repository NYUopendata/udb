using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Service.System;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using OpenData.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Models.ComBoBoxList
{
    public sealed  class DropDownList
    {
        public static List<UniversityMtlViewModel> GetCurrentUniversityMtlList()
        {
            IUniversityMtlService UniversityMtl = new UniversityMtlService();
            return UniversityMtl.GetCurrentUniversityList();
        }

		public static List<UniversityMtlViewModel> GetUniversityMtlList()
		{
			IUniversityMtlService UniversityMtl = new UniversityMtlService();
			return UniversityMtl.GetUniversityList();
		}
		public static List<UniversityMtlViewModel> GetPrivateUniversityMtlList()
		{
			IUniversityMtlService UniversityMtl = new UniversityMtlService();
			return UniversityMtl.GetPrivateUniversityList();
		}


		public static List<UniversityMtlViewModel> GetPublicUniversityMtlList()
		{
			IUniversityMtlService UniversityMtl = new UniversityMtlService();
			return UniversityMtl.GetPublicUniversityList();
		}

		public static SelectList GetCurrentUniversityList()
        {
            IUniversityMtlService UniversityMtl = new UniversityMtlService();
            var universityList = UniversityMtl.GetCurrentUniversityList().Select(c => new { c.UNIVERSITY_KEY, c.UNIVERSITY_CHT_NAME }).ToList();

            return new SelectList(universityList, "UNIVERSITY_KEY", "UNIVERSITY_CHT_NAME");
        }

		public static SelectList GetUniversityList()
		{
			IUniversityMtlService UniversityMtl = new UniversityMtlService();
			var universityList = UniversityMtl.GetUniversityList().Select(c => new { c.UNIVERSITY_KEY, c.UNIVERSITY_CHT_NAME }).ToList();

			return new SelectList(universityList, "UNIVERSITY_KEY", "UNIVERSITY_CHT_NAME");
		}


		public static SelectList GetPublicUniversityList()
        {
            IUniversityMtlService UniversityMtl = new UniversityMtlService();
            var universityList = UniversityMtl.GetPublicUniversityList().Select(c => new { c.UNIVERSITY_KEY, c.UNIVERSITY_CHT_NAME }).ToList();

            return new SelectList(universityList, "UNIVERSITY_KEY", "UNIVERSITY_CHT_NAME");
        }

        public static SelectList GetPrivateUniversityList()
        {
            IUniversityMtlService UniversityMtl = new UniversityMtlService();
            var universityList = UniversityMtl.GetPrivateUniversityList().Select(c => new { c.UNIVERSITY_KEY, c.UNIVERSITY_CHT_NAME }).ToList();

            return new SelectList(universityList, "UNIVERSITY_KEY", "UNIVERSITY_CHT_NAME");
        }
		
		public static SelectList GetPrivateCurrentUniversityList()
		{
			IUniversityMtlService UniversityMtl = new UniversityMtlService();
			var universityList = UniversityMtl.GetPrivateCurrentUniversityList().Select(c => new { c.UNIVERSITY_KEY, c.UNIVERSITY_CHT_NAME }).ToList();

			return new SelectList(universityList, "UNIVERSITY_KEY", "UNIVERSITY_CHT_NAME");
		}

     


        public static SelectList GetSemesterList()
		{
			var Semester = new[] { "1", "2"};

			return new SelectList(Semester);
		}

		public static SelectList GetTypeList()
		{
			var Type = new[] { "董事長", "董事", "監察人","公益監察人" };

			return new SelectList(Type);
		}

       
        public static List<HeipEduSystemViewModel> GetHeipEduSystemUnderMasterSList()
        {
            //二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)         
        List<HeipEduSystemViewModel> HeipSystemList;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SYS_HEIP_EDU_SYSTEM"))
            {
                var query = (from opendataStudent in db.SYS_HEIP_EDU_SYSTEM
                             where opendataStudent.ACTIVE.Equals("Y") && opendataStudent.HEIP_EDU_SYSTEM != "Other"
                             && !(new string[] { "2TA", "4TA" }.Contains(opendataStudent.HEIP_EDU_SYSTEM))
                             && !(new string[] { "D", "M" }.Contains(opendataStudent.LEVEL))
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


        public static List<HeipEduSystemViewModel> GetHeipEduSystemList()
        {
            //二專(日間) 二專(進修) 五專 學士班(日間) 學士班(進修) 碩士班(日間) 碩士在職專班 博士班
            List<HeipEduSystemViewModel> HeipSystemList;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SYS_HEIP_EDU_SYSTEM"))
            {
                var query = (from opendataStudent in db.SYS_HEIP_EDU_SYSTEM
                             where opendataStudent.ACTIVE.Equals("Y") && opendataStudent.HEIP_EDU_SYSTEM != "Other"
                             && !(new string[] { "2TA", "4TA" }.Contains(opendataStudent.HEIP_EDU_SYSTEM))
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

		public static List<HeipEduSystemViewModel> GetHeipEduSystemOfDayList()
		{
            //二專(日間)  五專 學士班(日間) 碩士班(日間) 博士班
            List<HeipEduSystemViewModel> HeipSystemList;
			using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SYS_HEIP_EDU_SYSTEM"))
			{
				var query = (from opendataStudent in db.SYS_HEIP_EDU_SYSTEM
							 where opendataStudent.ACTIVE.Equals("Y") && opendataStudent.HEIP_EDU_SYSTEM != "Other"
							 && !(opendataStudent.HEIP_EDU_SYSTEM.Contains("T"))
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

		public static List<HeipEduSystemViewModel> GetHeipEduSystemUnderBachelorOfDayList()
		{
            // 二專(日間) 學士班(日間) 五專
            List<HeipEduSystemViewModel> HeipSystemList;
			using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SYS_HEIP_EDU_SYSTEM"))
			{
				var query = (from opendataStudent in db.SYS_HEIP_EDU_SYSTEM
							 where opendataStudent.ACTIVE.Equals("Y") && !(opendataStudent.HEIP_EDU_SYSTEM.Contains("T"))
							 && opendataStudent.LEVEL.Contains("B")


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
            //二專(日間) 二專(進修) 五專 學士班(日間) 學士班(進修) 碩士班(日間) 碩士在職專班 博士班 附設進專 附設進院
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

        public static List<HeipEduSystemViewModel> GetHeipEduSystemOverBachelor()
        {
            //碩士班(日間) 碩士在職專班 博士班
            List<HeipEduSystemViewModel> HeipSystemList;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SYS_HEIP_EDU_SYSTEM"))
            {
                var query = (from opendataStudent in db.SYS_HEIP_EDU_SYSTEM
                             where opendataStudent.ACTIVE.Equals("Y") && opendataStudent.HEIP_EDU_SYSTEM != "Other" && (opendataStudent.LEVEL.Contains("D") || opendataStudent.LEVEL.Contains("M"))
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