using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Regex
{
    public class RegexPattern
    {
        public static string Mark => $@"[^\w\s] |[，,]|[/&()]";
        public static string Cht => @"[\u4E00-\u9FFF]";
        public static string Eng => @"[A-Za-z]+";
        public static string Number => @"[0-9]";
        public static string Special => @"[\[\]\{\}\(\)\/\|]|[,'、，「」]";
        public static string ChtSpecial => @"[/u3002/uff1b/uff0c/uff1a/u201c/u201d/uff08/uff09/u3001/uff1f/u300a/u300b]";

        // public static string EngAbbreviation=>@"[A-Z]+[.]+[A-Z]+[.]|[A-z][a-z]+[.]+[A-z]+[.]|[A-Z]+[.]+[A-Z]+[a-z]+[.]";
        public static string EngAbbreviation => @"(?=[A-Z])(?=.+[\.])(?=.[A-Za-z\.\/]+$).+";
    }
}
