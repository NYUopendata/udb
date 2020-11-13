namespace IntellectualProperty.Domain.SeedWork
{
    public abstract class Entity
    {
        private int _Id{get;set;}

        public virtual int Id { get { return _Id; }protected set { _Id = value; } }
    }
}