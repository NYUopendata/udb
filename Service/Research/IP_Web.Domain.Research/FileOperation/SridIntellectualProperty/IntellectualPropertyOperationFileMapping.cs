using IP_Web.Domain.Research.Entities.SridIntellectualProperty.API.Model;
using IP_Web.Domain.Research.Entities.SridIntellectualProperty.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.FileOperation.SridIntellectualProperty
{
    public class IntellectualPropertyOperationFileMapping : AbstractFileMapping<IntellectualPropertyDto>
    {
        public IntellectualPropertyOperationFileMapping() : base()
        {
        }

        public override void CreateDataFormFile(string[] contentHeaders, string[] columnValues)
        {
            string[] headers = GetContentHeader(contentHeaders);
            List<OrganizeItemDto> organizes = new List<OrganizeItemDto>();

            foreach (string header in OptionalHeaders)
            {
                string colValue = columnValues[Array.IndexOf(OptionalHeaders, header) + RequireHeaders.Length].Trim();
                OrganizeItemDto organize = new OrganizeItemDto
                {
                    Name = header,
                    Value = colValue
                };
                organizes.Add(organize);
            }

            IntellectualPropertyDto data = new IntellectualPropertyDto(
                columnValues[Array.IndexOf(headers, "年度")].Trim(),
                "-",
                columnValues[Array.IndexOf(headers, "學校代碼")].Trim(),
                columnValues[Array.IndexOf(headers, "學校名稱")].Trim(),
                columnValues[Array.IndexOf(headers, "方式")].Trim(),
                columnValues[Array.IndexOf(headers, "代表單位")].Trim(),
                organizes);

            _dataList.Add(data);
        }

        public override void CreateOptionalHeaders()
        {
            _requireHeaders = new string[] { "年度", "學校代碼", "學校名稱", "代表單位", "方式" };
        }

        public override void CreateRequireHeaders()
        {
            _optionalHeaders = new string[] { "科技部", "經濟部", "農委會", "內政部", "衛生福利部", "原子能委員會", "勞動部", "中研院", "故宮博物院", "其他部會", "不須繳交科發基金之金額" };
        }
    }
}
