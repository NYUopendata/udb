namespace IP_Web.Domain.Research.Entities.SridIntellectualProperty.Domain
{
    public class Organize
    {
        public string Id { get; }

        public string Name { get;}
        public decimal Dollar { get; set; }
        public string Comment { get; set; }

        public Organize(string id, string name, decimal dollar)
        {
            Id = id;
            Name = name;
            Dollar = dollar;
        }

        public Organize(string id, string name, string comment)
        {
            Id = id;
            Name = name;
            Comment = comment;
        }
    }
}
