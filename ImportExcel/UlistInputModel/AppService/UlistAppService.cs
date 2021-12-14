using ImportExcel.Kernal.FileMapping;
using ImportExcel.Ulist.Contracts;
using ImportExcel.UlistInputModel.Commands;
using ImportExcel.UlistInputModel.Mapping;
using ImportExcel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.AppService
{
    
    public class UlistAppService: IUlistAppService
    {
        public  IFileMapping<UniversityInfoCommand> UniversityInfoCommandList { get; private set; }

        public Dictionary<string, Univerty> UniversityList { get; set; }
        //public IReadOnlyDictionary<string, Univerty> UniversityList => _universityList;

        //private Dictionary<string, Univerty> _universityList;

        public UlistAppService()
        {
            UniversityList = new Dictionary<string, Univerty>();
            UniversityInfoCommandList = new UniversityInfoMapping();
        }

        public void AddUniversity(string[] headers,string[] values)
            =>UniversityInfoCommandList.CreateDataFormFile(headers, values);

        public void AddUniversity(AddUniversityDto university)
        {
            var un = new Univerty();
            un.Year = university.Year;
            un.CUSTOMIEZ_UNIVERSITY_ID = university.ExternalId;
            un.Univerty_ID = university.StatId;
            un.Univerty_Name = university.ChtName;
            un.Eng_Univerty_Name = university.EngName;
            un.BuildType = OpenDataInputModel.Shared.BuildType.FromString(university.BuildType);
            un.Uuniverty_Type = university.UniversityType;

            if (university.Url.Contains("http://") || university.Url.Contains("https://"))
                un.WebAddress = university.Url;
            else
                un.WebAddress = string.Format(@"http://{0}", university.Url);
            un.Comment = university.History;
            if (university.ExternalId != string.Empty)
            {
                if (!UniversityList.Any(x => x.Key.Equals(university.ExternalId)))
                    UniversityList.Add(university.ExternalId, un);
            }
        }

        public void AddDetail(AddDetailDto detail)
        {
            if(UniversityList.ContainsKey(detail.ExternalId))
            {
                var det = new Detail()
                {
                    UNIVERSITY_ID = detail.StatId
                    ,MODFIY_TYPE=MileStone.FromString(detail.MileStone)
                    ,COMMENT = detail.Comment
                };
                if (!string.IsNullOrEmpty(detail.Date))
                {
                    DateTime HistoryDate;
                    if (DateTime.TryParse(detail.Date, out HistoryDate))
                        det.DATE = HistoryDate.ToString("yyyy/MM");
                    else
                        det.DATE = detail.Date;
                }

                UniversityList[detail.ExternalId]
                    .Details
                    .Add(det);
            }
        }
    }
}
