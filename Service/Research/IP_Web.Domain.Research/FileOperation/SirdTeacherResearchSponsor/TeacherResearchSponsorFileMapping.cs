using IP_Web.Domain.Research.Entities.SirdTeacherResearchSponsor.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.FileOperation.SirdTeacherResearchSponsor
{
    public class TeacherResearchSponsorFileMapping : AbstractFileMapping<TeacherResearchSponsor>
    {
        public TeacherResearchSponsorFileMapping() : base()
        {
        }

        public override void CreateDataFormFile(string[] contentHeaders, string[] columnValues)
        {
            string[] headers = GetContentHeader(contentHeaders);
            TeacherResearchSponsor data = new TeacherResearchSponsor(
                columnValues[Array.IndexOf(headers, "年度")].Trim(),
                columnValues[Array.IndexOf(headers, "學校代碼")].Trim(),
                columnValues[Array.IndexOf(headers, "學校名稱")].Trim(),
                columnValues[Array.IndexOf(headers, "學系代碼")].Trim(),
                columnValues[Array.IndexOf(headers, "學系名稱")].Trim(),
                columnValues[Array.IndexOf(headers, "計畫主持人類別")].Trim(),
                columnValues[Array.IndexOf(headers, "計畫名稱")].Trim());
            foreach (string header in OptionalHeaders)
            {
                string colValue = columnValues[Array.IndexOf(OptionalHeaders, header) + RequireHeaders.Length - 1].Trim();
                data.AddSponsor(TeacherResearchSponsor.CreateSponsor(header, colValue));
            }
            _dataList.Add(data);
        }

        public override void CreateOptionalHeaders()
        {
            _optionalHeaders = new string[] {"教育部","科技部","經濟部","勞動部","農委會"
                ,"其他政府部門","企業資助金額(B)","其他單位資助金額(C)","學校自籌金額(D)" };
        }

        public override void CreateRequireHeaders()
        {
            _requireHeaders = new string[] { "年度", "學校代碼", "學校名稱","學系代碼","學系名稱","計畫主持人類別","計畫名稱" };
        }
    }
}
