using IP_Web.Domain.Entities.StatCard.Sample.Interface;

namespace IP_Web.Domain.Entities.StatCard.Sample
{
    public abstract class SampleData : ISampleData
    {
        public string ObjectId { get; set; }
        public double Total { get; set; }
    }
}