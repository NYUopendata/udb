using System.Linq;
using IP.Infrastructure.Domain.Kernal;
using IP.Universities.Domain.AggregateModels;
using IP.Universities.Domain.Kernel;

namespace IP.Universities.Domain.Validations
{
    public class UniversityValidation : ValidationContext<University>
    {
        public UniversityValidation(University entity) : base(entity)
        {

        }

        public override bool Validate()
        {
            var valid =
                CategoryIsNotNull() &&
                EducationSystemIsNotNull() &&
                StateIsNotNull() &&
                ChtNameIsNotNull() &&
                EngNameIsNotNull() &&
                ValidateMergeState(Entity.State);
            return valid;
        }

        private bool ValidateMergeState(UniversityState state)
        {
            if(state == UniversityState.Mergered ||
               state==UniversityState.Reorganized ||
               state== UniversityState.Recode)
               return ParentIdIsNotNull();
            else
                return true;
        }

        private bool CategoryIsNotNull() => Entity.Category != null ? true : false;
        private bool EducationSystemIsNotNull() => Entity.EducationSystem != null ? true : false;
        private bool StatIdIsNotNull() => Entity.StatId != null ? true:false;
        private bool ParentIdIsNotNull() => !string.IsNullOrEmpty(Entity.ParentId);
        private bool ExternalIdIsNotNull() => !string.IsNullOrEmpty(Entity.ExternalId);
        private bool ChtNameIsNotNull() => Entity.ChtName != null ? true : false;
        private bool EngNameIsNotNull() => Entity.EngName != null ? true : false;
        private bool StateIsNotNull() => Entity.State != null ? true:false;
    }
}