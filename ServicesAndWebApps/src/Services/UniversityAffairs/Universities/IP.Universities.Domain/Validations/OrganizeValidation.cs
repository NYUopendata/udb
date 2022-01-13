using System.Linq;
using IP.Universities.Domain.AggregateModels;
using IP.Universities.Domain.AggregateModels.Shared;
using IP.Universities.Domain.AggregateModels.UlistAggregate;
using IP.Universities.Domain.Exceptions;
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
            var valid = Entity.State switch
            {
                OperationState.PendingforReview=>
                    ExternalIdValid() && 
                    StatIdValid()&&
                    CategoryIsNotNull()&&
                    EducationSystemIsNotNull()&&
                    ChtNameValid() &&
                    EngNameValid() &&
                    UrlValid() &&
                    CommentValid(),
                OperationState.Active=>
                    ExternalIdValid() && 
                    StatIdValid()&&
                    CategoryIsNotNull()&&
                    EducationSystemIsNotNull()&&
                    ChtNameValid() &&
                    EngNameValid() &&
                    UrlValid() &&
                    CommentValid()&&
                    StatIsPending(),
                _=> true
            };
            if(!valid)
                throw new InvalidOperationStateException(Entity,$"Post-checks failed in state {Entity.State}");
            return valid;
        }

        private bool ExternalIdValid()
        {
            try
            {
                Entity.ExternalId.Validate();
            }
            catch
            {
                return false;
            }
            return true;
        }

        private bool StatIdValid()
        {
            try
            {
                Entity.StatId.Validate();
            }
            catch
            {
                return false;
            }
            return true;
        }

        private bool CategoryIsNotNull() => Entity.Category != null;
        private bool EducationSystemIsNotNull() => Entity.EducationSystem != null;

        private bool StatIsPending() => Entity.State == OperationState.PendingforReview;

        private bool HasHistory() => Entity.History.Any(x => x.MileStone == MileStone.New);

        private bool ChtNameValid()
        {
            try
            {
                Entity.ChtName.Validate();
            }
            catch
            {
                return false;
            }
            return true;
        }

        private bool EngNameValid()
        {
            try
            {
                Entity.EngName.Validate();
            }
            catch
            {
                return false;
            }
            return true;
        }

        private bool UrlValid()
        {
            try
            {
                Entity.Url.Validate();
            }
            catch
            {
                return false;
            }
            return true;
        }

        private bool CommentValid()
        {
            try
            {
                Entity.Comment.Validate();
            }
            catch
            {
                return false;
            }
            return true;
        }
    }
}