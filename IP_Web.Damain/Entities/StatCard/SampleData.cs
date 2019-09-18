using IP_Web.Domain.Entities.StatCard.Interface;

namespace IP_Web.Domain.Entities.StatCard
{
    public abstract class SampleData : ISampleData
    {
        public string ObjectId { get; set; }
        public double Total { get; set; }
    }
}