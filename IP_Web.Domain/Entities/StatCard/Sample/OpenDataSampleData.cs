using IP_Web.Domain.Entities.StatCard.Sample.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatCard.Sample
{
    public class OpenDataSampleData : SampleData, IOpenDataSampleData
    {
        public int Year { get; set; }
        public string Semester { get; set; }
        public string BuildType { get; set; }
        public string ItemType { get; set; }

        public OpenDataSampleData()
        {
            
        }

        public OpenDataSampleData(int year , string semester , string buildType,string itemType,string objectId,double total)
        {
            Year=year;
            Semester=semester;
            BuildType=buildType;
            ItemType=itemType;
            ObjectId=objectId;
            Total=total;
        }

        public static OpenDataSampleData FromValue(int year, string semester, string buildType, string itemType, string objectId, double total)
            => new OpenDataSampleData(year,semester,buildType,itemType,objectId,total);
    }
}