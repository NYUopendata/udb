using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherRecruitment.Entity
{
    public class Situation
    {
        internal Situation(string value, string count)
        {
            Value = value;
            if (value.Contains("未具本職"))
                MajorJob = YesOrNo.FromString("N");
            else
                MajorJob = YesOrNo.FromString("Y");
            if (value.Contains("不予再聘"))
                Id = "fired";
            if (value.Contains("再聘")&& value.Contains("不予")==false)
                Id = "rehired";
            if (value.Contains("新聘"))
                Id = "new";
            Count = Count.FromString(count);
        }

        public static Situation Create(string value, string count)
                => new Situation(value, count);

        public string Id { get; set; }
        public string Value { get; set; }
        public YesOrNo MajorJob { get; set; }
        public Count Count { get; set; }


    }
}
