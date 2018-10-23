using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace IP_Web.Models
{
    public class SiteTypeAttribute : ValidationAttribute
    {
        public string UserID { get; set; }

        public override bool IsValid(object value)
        {
            if (value == null)
            {
                return true;
            }
            List<string> User = new List<string>();
            User.Add("Stone");
            User.Add("fr730149");
            User.Add("yanghuic");
            User.Add("choukh");
            User.Add("karen");
            string Type = (String)value;
            if (Type == "CHART" && !User.Contains(UserID))
            {
                return false;
            }
            return true;
        }
    }
}