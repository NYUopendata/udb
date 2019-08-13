using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MediaLiteracyBackend.Helpers.UI.Editor
{
    public static class HtmlHelperExtensions
    {
        public static HtmlString DisplayForPhone(this HtmlHelper helper, string phoneNumber)
        {
            string strNumber = string.Empty;
            strNumber = phoneNumber;
            if (!string.IsNullOrEmpty(phoneNumber))
            {
                phoneNumber = phoneNumber.Replace("-", "");
                if (phoneNumber.Contains("-"))
                    strNumber = phoneNumber;
                {
                    if (phoneNumber.Contains("轉"))
                    {
                        string[] _N = phoneNumber.Split('轉');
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
                        switch (phoneNumber.Length.ToString())
                        {
                            case "6":
                                phoneNumber = phoneNumber.Insert(3, "-");
                                strNumber = phoneNumber;
                                break;

                            case "7":
                                phoneNumber = phoneNumber.Insert(3, "-");
                                strNumber = phoneNumber;
                                break;

                            case "8":
                                phoneNumber = phoneNumber.Insert(4, "-");
                                strNumber = phoneNumber;
                                break;
                        }
                    }
                }
            }
            //return strNumber;
            return new HtmlString(strNumber);
        }
    }
}