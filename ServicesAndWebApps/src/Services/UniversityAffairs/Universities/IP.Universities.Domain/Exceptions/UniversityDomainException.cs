using System;
namespace IP.Universities.Domain.Exceptions
{
    public class UniversityDomainException:Exception
    {
        public UniversityDomainException()
        {
            
        }

        public UniversityDomainException(string message):base(message)
        {
            
        }

        public UniversityDomainException(string message,Exception innerException)
            :base(message,innerException)
        {
            
        }
    }
}