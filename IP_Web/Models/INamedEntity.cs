namespace IP_Web.Models
{
    public interface INamedEntity
    {
        string Name { get; set; }
        string DisplayName { get; set; }
    }
}