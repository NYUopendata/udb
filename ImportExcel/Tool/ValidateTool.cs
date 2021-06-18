using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Tool
{
    public class ValidateTool
    {
        public static bool ValidateName(string str)
        {
            if (String.IsNullOrEmpty(str))
            {
                return false;
            }

            List<int> hyphen = new List<int> {
                Convert.ToInt32("2d", 16) //「-」
                ,  Convert.ToInt32("2c", 16) //「,」
            };

            int apostrophe = Convert.ToInt32("27", 16); //「'」

            List<int> dot = new List<int> {
                Convert.ToInt32("2e", 16) //「.」
                , Convert.ToInt32("2027", 16) //「‧」
                , Convert.ToInt32("ff0e", 16) //「．」
                , Convert.ToInt32("b7", 16) //「·」
            };

            int lSBracket = Convert.ToInt32("28", 16); //「(」
            int rSBracket = Convert.ToInt32("29", 16); //「)」
            int lBBracket = Convert.ToInt32("ff08", 16); //「（」
            int rBBracket = Convert.ToInt32("ff09", 16); //「）」

            bool flag = true;
            bool haveContent = false;
            for (int i = 0; i < str.Length; i++)
            {
                int dRange = Convert.ToInt32(Convert.ToChar(str.Substring(i, 1)));
                //判斷括號位置及是否重複出現
                if (dRange == lSBracket || dRange == rSBracket || dRange == lBBracket || dRange == rBBracket)
                {
                    string bracket = Convert.ToChar(dRange).ToString();
                    string anotherBracket;
                    if (str.IndexOf(bracket, i + 1) != -1)
                    {
                        flag = false;
                    }
                    else if (dRange == lSBracket)
                    {
                        anotherBracket = Convert.ToChar(rSBracket).ToString();
                        if (str.IndexOf(anotherBracket) == -1 || str.IndexOf(anotherBracket) <= i + 1)
                        {
                            flag = false;
                        }
                        else
                        {
                            flag = flag && true;
                        }
                    }
                    else if (dRange == rSBracket)
                    {
                        anotherBracket = Convert.ToChar(lSBracket).ToString();
                        if (str.IndexOf(anotherBracket) == -1 || str.IndexOf(anotherBracket) >= i - 1)
                        {
                            flag = false;
                        }
                        else
                        {
                            flag = flag && true;
                        }
                    }
                    else if (dRange == lBBracket)
                    {
                        anotherBracket = Convert.ToChar(rBBracket).ToString();
                        if (str.IndexOf(anotherBracket) == -1 || str.IndexOf(anotherBracket) <= i + 1)
                        {
                            flag = false;
                        }
                        else
                        {
                            flag = flag && true;
                        }
                    }
                    else if (dRange == rBBracket)
                    {
                        anotherBracket = Convert.ToChar(lBBracket).ToString();
                        if (str.IndexOf(anotherBracket) == -1 || str.IndexOf(anotherBracket) >= i - 1)
                        {
                            flag = false;
                        }
                        else
                        {
                            flag = flag && true;
                        }
                    }
                }
                //判斷是否出現非允許字元的存在
                else if (
                    IsChinese(dRange)
                    || IsEnglish(dRange)
                    || IsLatin(dRange))
                {
                    flag = flag && true;
                    haveContent = true;
                }
                else if (
                    IsSpace(dRange)
                    || hyphen.IndexOf(dRange) != -1
                    || dRange == apostrophe
                    || dot.IndexOf(dRange) != -1)
                {
                    flag = flag && true;
                }
                else
                {
                    flag = false;
                }
            }
            return flag && haveContent;
        }

        public static bool ValidateDegreeChinese(string str)
        {
            if (String.IsNullOrEmpty(str))
            {
                return false;
            }
            List<int> symbol = new List<int> {
                Convert.ToInt32("28", 16) //「(」
                , Convert.ToInt32("29", 16) //「)」
                , Convert.ToInt32("ff08", 16) //「（」
                , Convert.ToInt32("ff09", 16) //「）」
            };
            bool flag = true;
            bool haveContent = false;
            for (int i = 0; i < str.Length; i++)
            {
                int dRange = Convert.ToInt32(Convert.ToChar(str.Substring(i, 1)));
                if (IsChinese(dRange))
                {
                    flag = flag && true;
                    haveContent = true;
                }
                else if (symbol.IndexOf(dRange) != -1)
                {
                    flag = flag && true;
                }
                else
                {
                    flag = false;
                }
            }
            return flag && haveContent;
        }

        public static bool ValidateDegreeEnglish(string str)
        {
            if (String.IsNullOrEmpty(str))
            {
                return false;
            }

            List<int> symbol = new List<int> {
                Convert.ToInt32("2c", 16) //「,」
                , Convert.ToInt32("2f", 16) //「/」
                , Convert.ToInt32("27", 16) //「'」
                , Convert.ToInt32("2d", 16) //「-」
                , Convert.ToInt32("2e", 16) //「.」
                , Convert.ToInt32("28", 16) //「(」
                , Convert.ToInt32("29", 16) //「)」
                , Convert.ToInt32("ff08", 16) //「（」
                , Convert.ToInt32("ff09", 16) //「）」
            };
            bool flag = true;
            bool haveContent = false;
            for (int i = 0; i < str.Length; i++)
            {
                int dRange = Convert.ToInt32(Convert.ToChar(str.Substring(i, 1)));
                if (IsEnglish(dRange)
                    || IsSpace(dRange)
                    || IsLatin(dRange))
                {
                    flag = flag && true;
                    haveContent = true;
                }
                else if (symbol.IndexOf(dRange) != -1)
                {
                    flag = flag && true;
                }
                else
                {
                    flag = false;
                }
            }
            return flag && haveContent;
        }

        private static bool IsChinese(int utf8Code)
        {
            //UTF-8 中日韓統一表意文字1
            int cht1Max = Convert.ToInt32("9fff", 16);
            int cht1Min = Convert.ToInt32("4e00", 16);

            //UTF-8 中日韓相容表意文字2
            int cht2Max = Convert.ToInt32("fa6d", 16);
            int cht2Min = Convert.ToInt32("f900", 16);

            //UTF-8 中日韓統一表意文字擴充區A
            int cht3Max = Convert.ToInt32("4dbf", 16);
            int cht3Min = Convert.ToInt32("3400", 16);

            //UTF-16的高半區、UTF-16的低半區(中文造字區域)
            int utf16Max = Convert.ToInt32("dfff", 16);
            int utf16Min = Convert.ToInt32("d800", 16);

            return (utf8Code >= cht1Min && utf8Code <= cht1Max) || (utf8Code >= cht2Min && utf8Code <= cht2Max) || (utf8Code >= cht3Min && utf8Code <= cht3Max) || (utf8Code >= utf16Min && utf8Code <= utf16Max);
        }

        private static bool IsSpace(int utf8Code)
        {
            //空格
            List<int> space = new List<int> {
                Convert.ToInt32("20", 16)
                , Convert.ToInt32("a0", 16)
            };

            return space.IndexOf(utf8Code) != -1;
        }

        private static bool IsEnglish(int utf8Code)
        {
            //英文大寫
            int eBMax = Convert.ToInt32("5a", 16);
            int eBMin = Convert.ToInt32("41", 16);

            //英文小寫
            int eSMax = Convert.ToInt32("7a", 16);
            int eSMin = Convert.ToInt32("61", 16);

            return (utf8Code >= eBMin && utf8Code <= eBMax) || (utf8Code >= eSMin && utf8Code <= eSMax);
        }

        private static bool IsLatin(int utf8Code)
        {
            //拉丁字母擴充
            int latinMax = Convert.ToInt32("24f", 16);
            int latinMin = Convert.ToInt32("c0", 16);
            List<int> latinExclude = new List<int>
            {
                Convert.ToInt32("d7", 16)
                , Convert.ToInt32("f7", 16)
            };

            return (utf8Code >= latinMin && utf8Code <= latinMax && latinExclude.IndexOf(utf8Code) == -1);
        }
    }
}
