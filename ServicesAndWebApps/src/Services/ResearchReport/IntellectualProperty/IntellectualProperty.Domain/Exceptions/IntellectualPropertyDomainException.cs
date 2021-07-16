using System;

namespace IntellectualProperty.Domain.Exceptions
{
    public class IntellectualPropertyDomainException:Exception
    {
        public IntellectualPropertyDomainException()
        {
            
        }

        public IntellectualPropertyDomainException(string message)
            : base(message)
        { }

        public IntellectualPropertyDomainException(string message, Exception innerException)
            : base(message, innerException)
        { }
        
    }
}