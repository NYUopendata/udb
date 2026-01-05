using ImportExcel.OpenDataInputModel.Shared.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Kernal.Seed
{
    public interface IEntity
    {

    }

    public abstract class AbstractEntity : IEntity
    {
        public Guid Id { get; protected set; }
        public IReadOnlyCollection<IEventRequest> Events => _events.AsReadOnly();

        private List<IEventRequest> _events;

        public AbstractEntity()
        {
            Id = Guid.NewGuid();
            _events = new List<IEventRequest>();
        }

        public void AddEvent(IEventRequest iEvent)
        {
            if (iEvent == null)
                throw new ArgumentNullException(nameof(iEvent), "Event cannot be null");
            _events.Add(iEvent);
        }
    }
}
