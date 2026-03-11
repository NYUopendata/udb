using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Infrastructure.Helper.PageParameter;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace OpenInfoUnitTestProject.Infrastructure.Helper.PageParameter
{
    [TestClass]
    public class ParameterRequestTest
    {
        [TestMethod]
        public void PageSize_AllowZero_AsDefaultSentinel()
        {
            var request = new ParameterRequest
            {
                PageSize = 0,
                PageNumber = 0
            };

            Assert.AreEqual(0, request.PageSize);
            Assert.AreEqual(0, request.PageNumber);

            var results = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true);

            Assert.IsTrue(isValid);
        }

        [TestMethod]
        public void PageSize_Negative_Throws()
        {
            var request = new ParameterRequest();
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => request.PageSize = -1);
        }

        [TestMethod]
        public void PageNumber_Negative_Throws()
        {
            var request = new ParameterRequest();
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => request.PageNumber = -1);
        }
    }
}
