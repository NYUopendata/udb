using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.ReportDefinition
{
    public class OpenDataShardDefinition
    {
        public static string AcademicYearDescription => "係指【學年度】為篩選條件。";
        public static string YearDescription => "係指【年度】為篩選條件。";

        public static string PrepareBy => "1.	「編制內」專任教師：係指學校「員額」編制內教師，且有辦理退休撫卹者。國立及私立大學專任教師員額應依教育部核定教職員「員額編制」規定辦理；而直轄市立、縣(市)立者，則依地方政府規定辦理，並由所屬地方政府轉陳考試院核備之「員額編制」規定。";

        public static string SemesterDescription => "係指各學年度上、下學期，上學期為1；下學期為2。";

        public static string BuildTypeByPrivateDescription => "係指【私立】大專校院等分類。";
        public static string BuildTypeDescription => "係指【公立、私立】大專校院等分類。";
        public static string UniversityTypeDescription => "係指【一般大學、技專校院、宗教研修學院】等。";
        public static string UniversityFinancialTypeDescription => "係指【一般大學、技專校院】等。";
        public static string UniversityNameDescription => "係指【學校校名】。";

        public static string UnitNameDescription => "係指【學校院、系、所、學位學程、行政單位部門、處、室、各中心】之名稱。";
        public static string DepartmentNameDescription => "係指【學校系、所、學位學程】之名稱。";
        public static string CollegeDescription => "係指學校經教育部核定之【學院名稱】。";

        public static string EduSystemDescription => "係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班、附設進院、附設進專】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。";

        public static string EduSystemDayDescription => "係指日間【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)。";

        public static string RemarksCurrency => "本表之各項金額數據以新臺幣「元」為統計單位。";

        public static string NactionListPdf => "https://udb.moe.edu.tw/udata/Download/NationList/%E9%99%84%E9%8C%84%E5%9C%8B%E5%88%A5%E5%9C%B0%E5%8D%80%E4%BB%A3%E7%A2%BC";
    
        public static string EvaluationListPdf => "https://udb.moe.edu.tw/udata/Download/NationList/%E9%99%84%E9%8C%84%E5%9C%8B%E5%88%A5%E5%9C%B0%E5%8D%80%E4%BB%A3%E7%A2%BC";

    }
}