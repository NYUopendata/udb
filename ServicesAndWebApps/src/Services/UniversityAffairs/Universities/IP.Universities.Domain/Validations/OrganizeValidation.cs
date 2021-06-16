using System.ComponentModel.DataAnnotations;
using IP.Universities.Domain.AggregateModels.Shared;
using IP.Universities.Domain.AggregateModels.UlistAggregate;
using IP.Universities.Domain.Kernel;

namespace IP.Universities.Domain.Validations
{
    public class OrganizeValidation : ValidationContext<Organize>
    {
        public OrganizeValidation(Organize entity) : base(entity)
        {
        }

        public override bool Validate()
        {
            throw new System.NotImplementedException();
        }

        private bool ChtNameFormatIsMatch()
        {
            return false;
        }

        private bool EngNameFormatIsMatch()
        {
            return false;
        }
    }
}