using System;
using System.Collections.Generic;
using System.Linq;
using IntellectualProperty.Domain.SeedWork;
namespace IntellectualProperty.Domain.AggregatesModel
{
    /// <summary>
    /// 各種智慧財產權衍生運用總金額表
    /// </summary>
    public class IntellectualPropertyOperation:Entity,IAggregateRoot
    {
        public string Year { get;}
        public string IntellectualKey { get; set; }
        public int IntellectualSerialKey { get; set; }
        public string DataSource { get; set; }
        public string UniversityId { get; }
        public string UniversityName { get;}
        public string UniversityKey { get; set; }
        public string KindId => _kindId;
        private string _kindId { get; set; }
        public string Kind { get; }
        public string HaveData { get; private set; }
        public string Active { get; private set; }
        public string TrxDate { get; private set; }
        public string TrxUserKey { get; private set; }
        public int TrxUserSerialKey { get; private set; }

        public IReadOnlyCollection<Organize> OrganizeList => organizes.AsReadOnly();
        private List<Organize> organizes { get; set; }
        public IntellectualPropertyOperation()
        {
            organizes = new List<Organize>();
        }
        public IntellectualPropertyOperation(string year,string universityId,string universityName,string kind,@Organize organize =null):this()
        {
            Year = year;
            UniversityId = universityId;
            UniversityName = universityName;
            Kind = kind;
            _kindId = SwitchKindId(kind);
            if (organize != null)
                AddOrganize(organize);
        }

        public static IntellectualPropertyOperation New(string year, string universityId, string universityName, string kind)
        {
            return new IntellectualPropertyOperation(year, universityId, universityName, kind);
        }
        public Organize GetOrganize(string organ)
        {
            return organizes.Where(x => x.Name == organ).FirstOrDefault();
        }
        public void AddOrganize(Organize organize)
        {
            if (GetOrganize(organize.Name) == null)
            {
                organizes.Add(organize);
            }
        }
        public void AddOrganize(string organ, decimal dollar)
        {
            Organize org = GetOrganize(organ);
            if (org == null)
            {
                AddOrganize(new Organize(SwitchOrganizeId(organ),organ, dollar));
            }
            else
            {
                org.Dollar = dollar;
            }
        }
        public void AddOrganize(string organ, string comment)
        {
            Organize org = GetOrganize(organ);
            if (org == null)
            {
                AddOrganize(new Organize(SwitchOrganizeId(organ),organ, comment));
            }
            else
            {
                org.Comment = comment;
            }
        }
        private string SwitchKindId(string kind)=> kind switch
            {
                string cash when cash== "現金金額" => "Cash",
                string shares when shares == "股票股數" || shares == "股票-股數" => "Shares",
                string priceofshares when priceofshares == "股票股價" || priceofshares == "股票-股價" => "Price of shares",
                string other when other.Contains("其他") => "Other",
                _ => throw new ArgumentException("無法辨識運用方式",nameof(kind))
            };

        private string SwitchOrganizeId(string organ) => organ switch
        {
            "科技部" => "A",
            "經濟部"=>"B",
            "農委會"=>"C",
            "內政部"=>"D",
            "衛生福利部"=>"E",
            "原子能委員會"=>"H",
            "勞動部"=>"I",
            "中研院"=>"J",
            "故宮博物院"=>"K",
            "其他部會"=>"L",
            "不須繳交科發基金之金額"=>"M",
            _ => throw new ArgumentException("無法辨識單位名稱",nameof(organ))
        };
        
        public void SetComment(string organ, string comment)
        {
            Organize org = GetOrganize(organ);
            if (org != null)
            {
                org.Comment = comment;
            }
            else
            {
                AddOrganize(organ, comment);
            }
        }
    }
}