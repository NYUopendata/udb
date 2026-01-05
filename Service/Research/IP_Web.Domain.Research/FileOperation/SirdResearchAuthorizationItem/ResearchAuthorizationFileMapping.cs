using IP_Web.Domain.Research.Entities.SirdResearchAuthorization.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.FileOperation.ResearchAuthorizationItem
{
    public class ResearchAuthorizationFileMapping : AbstractFileMapping<ResearchAuthorization>
    {
        public ResearchAuthorizationFileMapping() : base()
        {
        }

        public override void CreateDataFormFile(string[] contentHeaders, string[] columnValues)
        {
            string[] headers = GetContentHeader(contentHeaders);
            ResearchAuthorization data = new ResearchAuthorization(
                columnValues[Array.IndexOf(headers, "年度")].Trim(),
                columnValues[Array.IndexOf(headers, "學校代碼")].Trim(),
                columnValues[Array.IndexOf(headers, "學校名稱")].Trim(),
                columnValues[Array.IndexOf(headers, "代表單位")].Trim());
            foreach (string header in OptionalHeaders)
            {
                string colValue = columnValues[Array.IndexOf(OptionalHeaders, header) + RequireHeaders.Length].Trim();
                data.AddAuthorizationItem(ResearchAuthorization.CreateAuthorizationItem(header, colValue));
            }
            _dataList.Add(data);
        }

        public override void CreateOptionalHeaders()
        {
            _optionalHeaders = new string[] { "中華民國有實體審查專利公告數","中華民國有實體審查新品種數",
            "美國專利公告數",
            "其他國家有實體審查專利公告數","其他國家有實體審查新品種數",
            "已授權專利公告數","已授權新品種數"};
        }

        public override void CreateRequireHeaders()
        {
            _requireHeaders = new string[] { "年度", "學校代碼", "學校名稱","代表單位" };
        }
    }
}
