using IP_Web.Domain.Research.Kernal.Event;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entities.SridIntellectualProperty.API.Commands
{
    public class CreateIntellectualPropertyCommandHandler : IRequestHandler<CreateIntellectualPropertyCommand, bool>
    {
        public CreateIntellectualPropertyCommandHandler()
        {

        }
        public Task<bool> Handle(CreateIntellectualPropertyCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
