using IP.Infrastructure.Domain.Kernal;

namespace IP.Universities.Domain.Entities
{
    public class StatISCED:Entity
    {
        public int Level { get; set; }
        public string Code { get; set; }
        public string ChtName { get; set; }
        public string EngName { get; set; }
        public string FiledType { get; set; }
        public string Comment { get; set; }
    }
}