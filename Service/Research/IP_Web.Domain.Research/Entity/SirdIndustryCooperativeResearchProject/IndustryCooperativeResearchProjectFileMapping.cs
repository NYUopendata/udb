using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entity.SirdIndustryCooperativeResearchProject
{
    public class IndustryCooperativeResearchProjectFileMapping
    {
        private string[] _requireHeaders { get; set; }
        public string[] RequireHeaders => _requireHeaders;

        private string[] _optionalHeaders { get; set; }

        public string[] OptionalHeaders => _optionalHeaders;

        public IReadOnlyCollection<IndustryCooperativeResearchProject> DataList => _dataList.AsReadOnly();
        private List<IndustryCooperativeResearchProject> _dataList { get; set; }

        public void CreateRequireHeaders()
        {
            _requireHeaders = new string[] { "年度", "學校代碼", "學校名稱", };
            _optionalHeaders = new string[] { "全校總經費"
                , "政府部門資助產學合作計畫", "政府部門資助產學合作基礎/環境建構之補助計畫", "政府部門資助學術研究計畫", "政府部門資助委訓計畫", "政府部門資助其他計畫"
                , "企業部門資助產學合作計畫", "企業部門資助產學合作基礎/環境建構之補助計畫", "企業部門資助委訓計畫"
                , "其他單位資助產學合作計畫", "其他單位資助產學合作基礎/環境建構之補助計畫","其他單位資助委訓計畫" };
        }

        public IndustryCooperativeResearchProjectFileMapping()
        {
            _dataList = new List<IndustryCooperativeResearchProject>();
            CreateRequireHeaders();
        }

        public string[] GetContentHeader(string[] contentHeader)
        {
            if (_requireHeaders == null)
                throw new ArgumentException("RequireHeader can't be null", nameof(RequireHeaders));
            if (_optionalHeaders == null && contentHeader.Count() < _requireHeaders.Count())
                throw new Exception($"requiredHeader count '{ RequireHeaders.Count()}' is bigger then csv header count '{contentHeader.Count()}'");
            if (contentHeader.Count() > (_requireHeaders.Count() + (_optionalHeaders == null ? 0 : _optionalHeaders.Count())))
                throw new Exception($"csv header count '{contentHeader.Count()}'  is larger  then required '{_requireHeaders.Count()}' and optional '{_optionalHeaders.Count()}' headers count");
            foreach (var requiredHeader in new HashSet<string>(_requireHeaders))
            {
                if (!contentHeader.Contains(requiredHeader))
                    throw new Exception($"does not contain required header '{requiredHeader}'");
            }
            return contentHeader.ToArray();
        }

        public void CreateDataFormFile(string[] contentHeaders, string[] columnValues)
        {
            string[] headers = GetContentHeader(contentHeaders);
            IndustryCooperativeResearchProject data = new IndustryCooperativeResearchProject(
                columnValues[Array.IndexOf(headers, "年度")].Trim(),
                columnValues[Array.IndexOf(headers, "學校代碼")].Trim(),
                columnValues[Array.IndexOf(headers, "學校名稱")].Trim());
            foreach (string header in OptionalHeaders)
            {
                string colValue = columnValues[Array.IndexOf(OptionalHeaders, header) + RequireHeaders.Length].Trim();
                data.AddResearchProject(IndustryCooperativeResearchProject.CreateResearchProject(header, colValue));
            }
            _dataList.Add(data);
        }
    }
}
