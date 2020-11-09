using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class SIRD_INTELLECTUAL_PROPERTY_STATISTICS : BaseInputModel
    {
        public SIRD_INTELLECTUAL_PROPERTY_STATISTICS()
        {
            organizes = new List<Organize>();
        }
        [Display(Name = "學年度")]
        public string YEAR { get; set; }
        [Display(Name = "識別碼")]
        public string INTELLECTUAL_KEY { get; set; }
        [Display(Name = "修改次數")]
        public int INTELLECTUAL_SERIAL_KEY { get; set; }
        [Display(Name = "資料來源")]
        public string DATA_SOURCE { get; set; }
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }

        public string UniversityName { get; set; }
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }
        public string KindId
        {
            get {
                if (Kind.Contains("其他"))
                {
                    _kindId = "Other";
                }
                else
                {
                    switch (Kind)
                    {
                        case "現金金額":
                            _kindId =  "Cash";
                            break;
                        case "股票股數":
                            _kindId = "Shares";
                            break;
                        case "股票-股數":
                            _kindId = "Shares";
                            break;
                        case "股票股價":
                            _kindId = "Price of shares";
                            break;
                        case "股票-股價":
                            _kindId = "Price of shares";
                            break;
                    }
                }

                return _kindId;
            }
        }
        private string _kindId { get; set; }
        public string Kind { get; set; }

        public IReadOnlyCollection<Organize> OrganizeList => organizes.AsReadOnly();

        private List<Organize> organizes { get; set; }

        public Organize GetOrganize(string organ)
        {
            return organizes.Where(x => x.ORGANIZE == organ).FirstOrDefault();
        }
        public void AddOrganize(string organ, decimal dollar)
        {
            if(GetOrganize(organ)==null)
            {
                organizes.Add(
                new Organize
                {
                    ORGANIZE = organ,
                    DOLLAR = dollar
                });
            }
            
        }

        public void SetComment(string organ,string comment)
        {
            Organize org = GetOrganize(organ);
            if (org!=null)
            {
                org.Comment = comment;
            }
            else
            {
                organizes.Add(
                    new Organize
                    {
                        ORGANIZE = organ,
                        Comment = comment
                    });
            }
        }

        public void SetOtherDollar(string organ , decimal dollar)
        {
            Organize org = GetOrganize(organ);
            if (org != null)
            {
                org.DOLLAR = dollar;
            }
            else
            {
                organizes.Add(
                    new Organize
                    {
                        ORGANIZE = organ,
                        DOLLAR = dollar
                    });
            }
        }
    }

    public class Organize
    {
        [Display(Name = "部門")]
        public string ORGANIZE { get; set; }
        [Display(Name = "金額")]
        public decimal DOLLAR { get; set; }
        public string Comment { get; set; }
    }

    public class SirdIntellectualPropertyStatisticsReport
    {
        public IReadOnlyCollection<SIRD_INTELLECTUAL_PROPERTY_STATISTICS> DataList => _dataList.AsReadOnly();
        private List<SIRD_INTELLECTUAL_PROPERTY_STATISTICS> _dataList { get; set; }
        public SirdIntellectualPropertyStatisticsReport()
        {
            _dataList = new List<SIRD_INTELLECTUAL_PROPERTY_STATISTICS>();
        }

        public void AddDataRow(SIRD_INTELLECTUAL_PROPERTY_STATISTICS data)
        {
            if(!_dataList.Any(x=>x.UNIVERSITY_ID==data.UNIVERSITY_ID && x.KindId==data.KindId))
            {
                _dataList.Add(data);
            }
        }
    }
}
