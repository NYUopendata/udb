using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entity.SridIntellectualProperty
{
    public class SirdIntellectualPropertyOperationReport
    {
        private string[] _requireHeaders { get; set; }
        public string[] RequireHeaders => _requireHeaders;

        private string[] _optionalHeaders { get; set; }

        public string[] OptionalHeaders => _optionalHeaders;

        public IReadOnlyCollection<SirdIntellectualPropertyOperation> DataList => _dataList.AsReadOnly();
        private List<SirdIntellectualPropertyOperation> _dataList { get; set; }
        public SirdIntellectualPropertyOperationReport()
        {
            _dataList = new List<SirdIntellectualPropertyOperation>();
            CreateRequireHeaders();
        }

        public void CreateRequireHeaders()
        {
            _requireHeaders = new string[] { "年度","學校代碼","學校名稱","方式"};
            _optionalHeaders = new string[] { "科技部", "經濟部", "農委會", "內政部", "衛生福利部", "原子能委員會", "勞動部", "中研院", "故宮博物院", "其他部會", "不須繳交科發基金之金額" };
        }

        public void AddDataRow(SirdIntellectualPropertyOperation data)
        {
            if (!_dataList.Any(x => x.UniversityId == data.UniversityId && x.KindId == data.KindId))
            {
                _dataList.Add(data);
            }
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

        public void CreateDataFormFile(string[] contentHeaders,string[] columnValues)
        {
            string[] headers = GetContentHeader(contentHeaders);
            SirdIntellectualPropertyOperation data = new SirdIntellectualPropertyOperation(
                columnValues[Array.IndexOf(headers, "年度")].Trim(),
                columnValues[Array.IndexOf(headers, "學校代碼")].Trim(),
                columnValues[Array.IndexOf(headers, "學校名稱")].Trim(),
                columnValues[Array.IndexOf(headers, "方式")].Trim());

            bool otherDataisExist = DataList.Any(x => x.UniversityId == data.UniversityId && x.KindId == "Other");
            string itemType = string.Empty;
            if (data.Kind == "其他項目說明" || data.Kind == "其他-項目說明")
                itemType = "otherComment";
            if (data.Kind == "其他項目金額" || data.Kind == "其他-合計金額")
                itemType = "otherDollar";

            foreach (string header in OptionalHeaders)
            {
                string colValue = columnValues[Array.IndexOf(OptionalHeaders, header) + RequireHeaders.Length].Trim();
                CreateOrganizeFormFile(data, otherDataisExist, itemType, header, colValue);
            }
            if(!otherDataisExist)
                _dataList.Add(data);
        }

        private SirdIntellectualPropertyOperation CreateOrganizeFormFile(SirdIntellectualPropertyOperation entity,bool otherDataIsExist,string itemType,string organize,string value)
        {
            switch (itemType)
            {
                case "otherComment":
                    if (otherDataIsExist)
                        _dataList.Where(x => x.UniversityId == entity.UniversityId && x.KindId == "Other").FirstOrDefault().SetComment(organize, value);
                    else
                        entity.SetComment(organize, value);
                    break;
                case "otherDollar":
                    if (otherDataIsExist)
                        _dataList.Where(x => x.UniversityId == entity.UniversityId && x.KindId == "Other").FirstOrDefault().SetOtherDollar(organize, decimal.Parse(value));
                    else
                        entity.SetOtherDollar(organize, decimal.Parse(value));
                    break;
                default:
                    entity.AddOrganize(organize, decimal.Parse(value));
                    break;
            }
            return entity;
        }
    }
}
