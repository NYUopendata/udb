using IP_Web.Domain.Research.Entity.SirdResearchAuthorization.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.FileOperation.SirdResearchAuthorizationItem
{
    public class SirdResearchAuthorizationFileMapping : AbstractFileMapping<SirdResearchAuthorization>
    {
        public SirdResearchAuthorizationFileMapping() : base()
        {
        }

        public override void CreateDataFormFile(string[] contentHeaders, string[] columnValues)
        {
            string[] headers = GetContentHeader(contentHeaders);
            SirdResearchAuthorization data = new SirdResearchAuthorization(
                columnValues[Array.IndexOf(headers, "年度")].Trim(),
                columnValues[Array.IndexOf(headers, "學校代碼")].Trim(),
                columnValues[Array.IndexOf(headers, "學校名稱")].Trim());
            foreach (string header in OptionalHeaders)
            {
                string colValue = columnValues[Array.IndexOf(OptionalHeaders, header) + RequireHeaders.Length].Trim();
                data.AddAuthorizationItem(SirdResearchAuthorization.CreateAuthorizationItem(header, colValue));
            }
            _dataList.Add(data);
        }

        public override void CreateOptionalHeaders()
        {
            _requireHeaders = new string[] { "年度", "學校代碼", "學校名稱", };
        }

        public override void CreateRequireHeaders()
        {
            _optionalHeaders = new string[] { "中華民國有實體審查專利公告數","中華民國有實體審查新品種數","中華民國專利",
            "美國專利公告數",
            "其他國家有實體審查專利公告數","其他國家有實體審查新品種數",
            "國外專利",
            "已授權專利公告數","已授權新品種數","授權數"};
        }
    }
}
