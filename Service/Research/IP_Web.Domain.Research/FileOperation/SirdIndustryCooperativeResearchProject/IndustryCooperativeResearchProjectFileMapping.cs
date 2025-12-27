using IP_Web.Domain.Research.Entities;
using IP_Web.Domain.Research.Entities.SirdIndustryCooperativeResearchProject.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.FileOperation.SirdIndustryCooperativeResearchProject
{
    
    public class IndustryCooperativeResearchProjectFileMapping : AbstractFileMapping<IndustryCooperativeResearchProject>
    {
        public IndustryCooperativeResearchProjectFileMapping():base()
        {
        }

        public override void CreateDataFormFile(string[] contentHeaders, string[] columnValues)
        {
            string[] headers = GetContentHeader(contentHeaders);
            IndustryCooperativeResearchProject data = new IndustryCooperativeResearchProject(
                columnValues[Array.IndexOf(headers, "年度")].Trim(),
                columnValues[Array.IndexOf(headers, "學校代碼")].Trim(),
                columnValues[Array.IndexOf(headers, "學校名稱")].Trim(),
                columnValues[Array.IndexOf(headers, "代表單位")].Trim()
                );
            foreach (string header in OptionalHeaders)
            {
                string colValue = columnValues[Array.IndexOf(OptionalHeaders, header) + RequireHeaders.Length].Trim();
                data.AddResearchProject(IndustryCooperativeResearchProject.CreateResearchProject(header, colValue));
            }
            _dataList.Add(data);
        }

        public override void CreateRequireHeaders()
        {
            _requireHeaders = new string[] { "年度", "學校代碼", "學校名稱", "代表單位" };
        }

        public override void CreateOptionalHeaders()
        {
            _optionalHeaders = new string[] { "全校總經費"
                , "政府部門資助產學合作計畫", "政府部門資助產學合作基礎/環境建構之補助計畫", "政府部門資助學術研究計畫", "政府部門資助委訓計畫", "政府部門資助其他計畫"
                , "企業部門資助產學合作計畫", "企業部門資助產學合作基礎/環境建構之補助計畫", "企業部門資助委訓計畫"
                , "其他單位資助產學合作計畫", "其他單位資助產學合作基礎/環境建構之補助計畫","其他單位資助委訓計畫" };
        }
    }
}
