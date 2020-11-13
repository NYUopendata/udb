using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entities.SirdIndustryCooperativeResearchProject.Domain
{
    public class ResearchProject
    {
        public string FundCategroy { get;}
        public string FundCategoryId { get; }
        public string ProjectCategoryId { get; }
        public decimal Dollar { get; }

        //    //FundCategoryId
        //    //G:政府部分資助
        //    //E: 企業部門資助
        //    //O:其他單位資助
        //    // T:全校總經費

        //    //ProjectCategoryId
        //    //A:產學合作計畫
        //    //B: 產學合作基礎／環境建構之補助計畫
        //    //C:學術研究計畫
        //    //D:委訓計畫
        //    //E1:其他計畫
        //    //N:全校總經費

        public ResearchProject(string fundCategroy, decimal dollar)
        {
            FundCategroy = fundCategroy;
            Dollar = dollar;
            if (fundCategroy.Contains("全校總經費"))
                FundCategoryId = "T";
            if (fundCategroy.Contains("政府部門"))
                FundCategoryId = "G";
            if (fundCategroy.Contains("企業部門"))
                FundCategoryId = "E";
            if (fundCategroy.Contains("其他單位"))
                FundCategoryId = "O";
            if (fundCategroy.Contains("全校總經費"))
                ProjectCategoryId = "N";
            if (fundCategroy.Contains("產學合作計畫"))
                ProjectCategoryId = "A";
            if (fundCategroy.Contains("產學合作基礎/環境建構之補助計畫"))
                ProjectCategoryId = "B";
            if (fundCategroy.Contains("學術研究計畫"))
                ProjectCategoryId = "C";
            if (fundCategroy.Contains("委訓計畫"))
                ProjectCategoryId = "D";
            if (fundCategroy.Contains("其他計畫"))
                ProjectCategoryId = "E1";
        }
    }
}
