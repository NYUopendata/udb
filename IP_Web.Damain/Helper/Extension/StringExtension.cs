using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace IP_Web.Damain.Helper.Extension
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