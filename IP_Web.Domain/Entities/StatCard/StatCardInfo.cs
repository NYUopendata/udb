using IP_Web.Domain.Entities.StatCard.Interface;

namespace IP_Web.Domain.Entities.StatCard
{
    public class StatCardInfo : ICardInfo
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public double Total { get; set; }
    }
}