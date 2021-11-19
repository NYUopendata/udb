using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helper.Validation
{
    public class RegularExpressPattern
    {
        public const string StatISCEDIdFormat = @"^[0-9]{8}+$";

        public const string StatUniversityIdFormat = @"^[0-9][AR][0-9]{2}+$|^[0-9]+$";

        public const string DateTimeNumberFormat = @"^\d{5}$";

        public const string AdDateTimeFormat = @"(?<year>(^(19|20)?[0-9]{2}))[- \/.](?<month>(0?[1-9]|1[012]))[- \/.](?<date>(0?[1-9]|[12][0-9]|3[01]))*$";

        public const string ROCDateTimeFormat = @"(?<year>^1[0-9]{2}|^9[0-9]|^8[0-9])[.|\/|-]?(?<month>1[0-2]|0?[1-9]{1,2})[.|\/|-]?(?<date>0?[0-9]{1}|[12][0-9]|3[01])";

        public const string ROCTelecomEncodeFormat = @"(^02)([0-9]{8})|^03[0-9]{7}|^037[0-9]{6}|(^042|^043)[0-9]{7}|(^047|^048)[0-9]{6}|(^049)([0-9]{7})|(^05)([0-9]{7})|(^06)([0-9]{7})|(^07)([0-9]{7})|(^089)([0-9]{6})|(^08)([0-9]{7})|(^082)([0-9]{6})";

        public const string TelecomNumberFormat = @"^[0-9]+$";

        public const string HtmlEncodeFormat = @"(&#)(\w)+(;)";

        public const string ChineseWordDateFormat = @"((民國)?([一二三四五六七八九十]+年))?([一二三四五六七八九十]+月)?([一二三四五六七八九十]+日)?|[一二三四五六七八九十]+學年";

        /// <summary>
        /// 英文對象名稱，允許大小寫英文、數字、底線、空白、&()（）,，’'-.;/、符號，不可全部填寫數字符號
        /// </summary>
        public const string EnglishEduationOrganizeName = @"(?![\d &()（）,，’'-.;/、]+$)(^[\w\s&()（）,，’'-.;/、]+$)";
    }
}