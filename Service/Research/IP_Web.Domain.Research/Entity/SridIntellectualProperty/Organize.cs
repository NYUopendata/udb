using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entity.SridIntellectualProperty
{
    public class Organize
    {
        public string Id { get; }
        //{
        //    get
        //    {
        //        string _Id = "-";
        //        if (string.IsNullOrEmpty(Name))
        //            return _Id;
        //        switch (Name)
        //            {
        //                case "科技部":
        //                    _Id = "A";
        //                    break;
        //                case "經濟部":
        //                    _Id = "B";
        //                    break;
        //                case "農委會":
        //                    _Id = "C";
        //                    break;
        //                case "內政部":
        //                    _Id = "D";
        //                    break;
        //                case "衛生福利部":
        //                    _Id = "E";
        //                    break;
        //                case "原子能委員會":
        //                    _Id = "H";
        //                    break;
        //                case "勞動部":
        //                    _Id = "I";
        //                    break;
        //                case "中研院":
        //                    _Id = "J";
        //                    break;
        //                case "故宮博物院":
        //                    _Id = "K";
        //                    break;
        //                case "其他部會":
        //                    _Id = "L";
        //                    break;
        //                case "不須繳交科發基金之金額":
        //                    _Id = "M";
        //                    break;
        //                default:
        //                    break;
        //            }
        //        return _Id;
        //    }
        //}
        public string Name { get;}
        public decimal Dollar { get; set; }
        public string Comment { get; set; }

        public Organize(string id,string name, decimal dollar) => (Id,Name, Dollar) = (id,name, dollar);

        public Organize(string id,string name, string comment) => (Id,Name, Comment) = (id,name, comment);
    }
}
