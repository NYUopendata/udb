using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace ImportExcel.RegexTool
{
    public class RegexHelper
    {
        public static bool checkStatus { get; set; }
        public static string message { get; set; }
        public static Regex RegexPttern(string Pattern)
        {
            Regex rx = new Regex(Pattern, RegexOptions.IgnoreCase);
            return rx;
        }
        public static bool Repeat(string context)
        {
            string pattern = @"[\u4E00-\u9FFF]";

            Regex rx = RegexPttern(pattern);

            MatchCollection matches = rx.Matches(context);
            Match m = Regex.Match(context, pattern, RegexOptions.IgnoreCase);

            var replacment = @"、";
            var replaceContext = ReplacePunctuationMarks(context, replacment);
            if (!context.Equals(replaceContext))
            {
                Console.WriteLine($@"source:{context};replace:{replaceContext}");
                context = replaceContext;
            }

            Console.WriteLine($"check:{context}");
            string[] strwordList = context.Split("、");

            for (int i = 0; i < strwordList.Length; i++)
            {
                int checkCount = 0;
                foreach (var strword in strwordList)
                {
                    if (strword.Equals(strwordList[i]))
                    {
                        checkCount += 1;
                    }

                    if (checkCount > 1)
                    {
                        Console.WriteLine($@"message=>[{strword}]");
                        Console.WriteLine($"Mark:checkWord{strword}=>{strwordList[i]} ||checkWordCount: {checkCount}");
                        checkStatus = true;
                        message = strword;
                        return true;
                    }

                }
            }

            return false;
            // Report the number of matches found.
            // Console.WriteLine("{0} matches found in:\n   {1}",
            //                   matches.Count,
            //                   text);
            // if (matches.Count > 0)
            //     return true;
            // else
            //     return false;
        }
        public static string ReplacePunctuationMarks(string context, string replacment)
        {
            string result = RegexPttern(RegexPattern.Mark).Replace(context, replacment);

            return result;
        }

        public static string GetRegexPtternContext(string context, string pattern)
        {
            var matchesContext = RegexPttern(pattern).Matches(context).ToList();
            var result = String.Join(",", matchesContext);
            if (!String.IsNullOrEmpty(result))
                WriteService.WriteLog($"pattern:{pattern} ;match:{result}");
            return result;
        }
        public static void RepeatAB()
        {
            string s = "T:  2 YE    I:  4 YE";
            Match m = Regex.Match(s, "(?'marker'(T|I)):(?'content'.+?)");
            var sb = new StringBuilder();
            while (m.Success)
            {
                string Marker = m.Groups["marker"].Value; // (T: or I:) 
                string Content = m.Groups["content"].Value; // (2 YE or 4 YE) 
                m = m.NextMatch();
            }
            sb.Append(m.Success);
            sb.AppendLine();

            Console.WriteLine(sb);
        }


    }
}
}
