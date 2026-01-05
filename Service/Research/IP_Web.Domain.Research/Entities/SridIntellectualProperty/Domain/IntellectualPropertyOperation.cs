using Infrastructure.Helper.Domain.Interface;
using IP_Web.Domain.Research.Kernal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entities.SridIntellectualProperty.Domain
{
    /// <summary>
    /// 各種智慧財產權衍生運用總金額表
    /// </summary>
    public class IntellectualPropertyOperation : Entity, Kernal.IAggregateRoot
    {
        public string Year { get; }
        public string IntellectualKey { get; set; }
        public int IntellectualSerialKey { get; set; }
        public string DataSource { get; set; }
        public string UniversityId { get; }
        public string UniversityName { get; }
        public string UniversityKey { get; set; }
        public string KindId => _kindId;
        private string _kindId { get; set; }
        public string RepresentativeUnit { get; private set; }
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

        public IntellectualPropertyOperation(string year, string universityId, string universityName, string kind, @Organize organize = null) : this()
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
            if (GetOrganize(organ) == null)
            {
                AddOrganize(new Organize(SwitchOrganizeId(organ), organ, dollar));
            }
        }

        public void AddOrganize(string organ, string comment)
        {
            if (GetOrganize(organ) == null)
            {
                AddOrganize(new Organize(SwitchOrganizeId(organ), organ, comment));
            }
        }

        public void SetRepresentativeUnit(string unit)
        {
            RepresentativeUnit = unit;
        }

        private string SwitchKindId(string kind)
        {
            string id = string.Empty;
            if (kind.Contains("其他"))
            {
                id = "Other";
            }
            else
            {
                switch (kind)
                {
                    case "現金金額":
                        id = "Cash";
                        break;

                    case "股票股數":
                        id = "Shares";
                        break;

                    case "股票-股數":
                        id = "Shares";
                        break;

                    case "股票股價":
                        id = "Price of shares";
                        break;

                    case "股票-股價":
                        id = "Price of shares";
                        break;
                }
            }
            return id;
        }

        private string SwitchOrganizeId(string organ)
        {
            string _Id = "-";
            if (string.IsNullOrEmpty(organ))
                return _Id;
            switch (organ)
            {
                case "科技部":
                    _Id = "A";
                    break;

                case "經濟部":
                    _Id = "B";
                    break;

                case "農委會":
                    _Id = "C";
                    break;

                case "內政部":
                    _Id = "D";
                    break;

                case "衛生福利部":
                    _Id = "E";
                    break;

                case "原子能委員會":
                    _Id = "H";
                    break;

                case "勞動部":
                    _Id = "I";
                    break;

                case "中研院":
                    _Id = "J";
                    break;

                case "故宮博物院":
                    _Id = "K";
                    break;

                case "其他部會":
                    _Id = "L";
                    break;

                case "不須繳交科發基金之金額":
                    _Id = "M";
                    break;

                default:
                    break;
            }
            return _Id;
        }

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

        public void SetOtherDollar(string organ, decimal dollar)
        {
            Organize org = GetOrganize(organ);
            if (org != null)
            {
                org.Dollar = dollar;
            }
            else
            {
                AddOrganize(organ, dollar);
            }
        }

        public void SetPublishStatus()
        {
        }
    }
}