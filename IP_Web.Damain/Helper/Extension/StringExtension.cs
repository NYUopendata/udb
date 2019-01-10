using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace IP_Web.Domain.Helper.Extension
{
    public static class StringExtension
    {
        public static bool IsChinese(this string strChinese)
        {
            bool bresult = true;
            int dRange = 0;
            int dstringmax = Convert.ToInt32("9fff", 16);
            int dstringmin = Convert.ToInt32("4e00", 16);
            for (int i = 0; i < strChinese.Length; i++)
            {
                dRange = Convert.ToInt32(Convert.ToChar(strChinese.Substring(i, 1)));
                if (dRange >= dstringmin && dRange < dstringmax)
                {
                    bresult = true;
                    break;
                }
                else
                {
                    bresult = false;
                }
            }
            return bresult;
        }

        public static string HtmlDecodeGenerateCorrectChineseWord(this string param)
        {
            return HtmlDecodeString.GenerateCorrect(param);
        }

        public static string TransferPhoneAddDash(this string Number)
        {
            string strNumber = string.Empty;
            strNumber = Number;
            if (!string.IsNullOrEmpty(Number))
            {
                Number = Number.Replace("-", "");
                if (Number.Contains("-"))
                    strNumber = Number;
                {
                    if (Number.Contains("轉"))
                    {
                        string[] _N = Number.Split('轉');
                        switch (_N[0].Length.ToString())
                        {
                            case "7":
                                _N[0] = _N[0].Insert(3, "-");
                                break;

                            case "8":
                                _N[0] = _N[0].Insert(4, "-");
                                break;
                        }
                        strNumber = string.Join("轉", _N);
                    }
                    else
                    {
                        switch (Number.Length.ToString())
                        {
                            case "6":
                                Number = Number.Insert(3, "-");
                                strNumber = Number;
                                break;

                            case "7":
                                Number = Number.Insert(3, "-");
                                strNumber = Number;
                                break;

                            case "8":
                                Number = Number.Insert(4, "-");
                                strNumber = Number;
                                break;
                        }
                    }
                }
            }
            return strNumber;
        }

        private static bool CheckPhoneNumber(this string PhoneNumber)
        {
            bool Format = false;
            string AreaNumber, Number = string.Empty;
            if (string.IsNullOrEmpty(PhoneNumber))
                return Format;
            string[] strSplit = PhoneNumber.Split('-');
            if (strSplit.Length < 1)
                return Format;
            AreaNumber = strSplit[0];
            Number = strSplit[1];
            if (string.IsNullOrEmpty(AreaNumber) && string.IsNullOrEmpty(Number))
                return Format;
            if (!string.IsNullOrEmpty(AreaNumber))
            {
                if (AreaNumber.Contains("無") || Number.Contains("無"))
                    return true;
            }
            if (!string.IsNullOrEmpty(Number))
            {
                if (Number.Contains("無"))
                    return true;
            }
            if (Number.Contains("轉"))
                Number = Number.Substring(0, Number.IndexOf("轉"));
            switch (AreaNumber)
            {
                case "02":
                    if (Number.Replace("-", "").Length == 8) Format = true;
                    break;

                case "03":
                    if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "037":
                    if (Number.Replace("-", "").Length == 6) Format = true;
                    break;

                case "04":
                    if (Number.StartsWith("2") || Number.StartsWith("3"))
                        if (Number.Replace("-", "").Length == 8) Format = true;
                    if (Number.StartsWith("7") || Number.StartsWith("8"))
                        if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "049":
                    if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "05":
                    if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "06":
                    if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "07":
                    if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "089":
                    if (Number.Replace("-", "").Length == 6) Format = true;
                    break;

                case "08":
                    if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "082":
                    if (Number.Replace("-", "").Length == 6) Format = true;
                    break;
            }
            return Format;
        }

        public static string TranslateForeignIdenity(this string ForeignIdenity)
        {
            string ForeignIdenityCode = ForeignIdenity;
            if (ForeignIdenity.Contains("外籍"))
                ForeignIdenityCode = "Foreign";
            if (ForeignIdenity.Contains("僑生"))
                ForeignIdenityCode = "Overseas";
            if (ForeignIdenity.Contains("港澳"))
                ForeignIdenityCode = "Hk";
            if (ForeignIdenity.Contains("大陸"))
                ForeignIdenityCode = "China";
            return ForeignIdenityCode;
        }

        public static string TranslateLanguageCode(this string language)
        {
            string code = string.Empty;
            switch (language)
            {
                case "中文":
                    code = CodeList.Language.C.ToString();
                    break;

                case "英文":
                    code = CodeList.Language.E.ToString();
                    break;

                case "中文及英文":
                    code = CodeList.Language.CE.ToString();
                    break;

                case "其他":
                    code = CodeList.Language.O.ToString();
                    break;

                default:
                    code = language;
                    break;
            }
            return code;
        }

        public static bool ContainNumber(this string word)
        {
            Regex NumandEG = new Regex("[^A-Za-z0-9]");
            return !NumandEG.IsMatch(word);
        }

        public static string GetNumber(this string word)
        {
            return Regex.Replace(word, "[^0-9]", "");
        }
    }

    internal static class CodeList
    {
        /// <summary>
        /// 語言別
        /// </summary>
        internal enum Language
        {
            C, E, CE, O
        }
    }

    internal class HtmlDecodeString
    {
        private bool _EncodeErrorStringSuccess { get; set; }

        private string _CorrectString { get; set; }

        internal string HtmlDecodeError(string param)
        {
            if (string.IsNullOrEmpty(param))
                return param;
            Regex regex = new Regex(@"[,'.‧，。？~！：‘“”’【】（）]");
            IEnumerator paramchar = param.GetEnumerator();
            string tempString = string.Empty;
            string DecodeString = string.Empty;
            string newErrorparam = string.Empty;

            while (paramchar.MoveNext())
            {
                if (paramchar.Current == null)
                    break;
                if (_EncodeErrorStringSuccess)
                    break;
                if (regex.IsMatch(paramchar.Current.ToString()))
                {
                    _CorrectString += paramchar.Current.ToString();
                    int startIndex = param.IndexOf(paramchar.Current.ToString());
                    newErrorparam = param.Remove(startIndex, paramchar.Current.ToString().Length);
                    if (newErrorparam.Length > 0)
                        HtmlDecodeError(newErrorparam);
                    else
                    {
                        _EncodeErrorStringSuccess = true;
                        continue;
                    }
                }
                if (StringExtension.IsChinese(paramchar.Current.ToString()))
                {
                    DecodeString = paramchar.Current.ToString();
                    _CorrectString += DecodeString;
                    int startIndex = param.IndexOf(paramchar.Current.ToString());
                    newErrorparam = param.Remove(startIndex, DecodeString.Length);
                    if (newErrorparam.Length > 0)
                        HtmlDecodeError(newErrorparam);
                    else
                    {
                        _EncodeErrorStringSuccess = true;
                        continue;
                    }
                }
                else
                {
                    int StartError = param.IndexOf(paramchar.Current.ToString());
                    int EndError = param.IndexOf(";");
                    DecodeString = HttpUtility.HtmlDecode(string.Join("", param.Skip(StartError).Take(EndError - StartError + 1).ToArray()));
                    _CorrectString += DecodeString;
                    newErrorparam = param.Remove(StartError, EndError - StartError + 1);
                    if (newErrorparam.Length > 0)
                        HtmlDecodeError(newErrorparam);
                    else
                    {
                        _EncodeErrorStringSuccess = true;
                        continue;
                    }
                }
            }
            return _CorrectString;
        }

        public static string GenerateCorrect(string param)
        {
            HtmlDecodeString decode = new HtmlDecodeString
            {
                _EncodeErrorStringSuccess = false
            };
            return decode.HtmlDecodeError(param);
        }
    }
}