using Infrastructure.Helper.Password;
using Infrastructure.Helper.Password.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Infrastructure.Shared.Helper.Password
{
    public class PasswordGeneratorSpec
    {
        public IPasswordGenerator _passwordGenerator { get; }
        private const string BASE64_REGEX = @"^(?:[A-Za-z0-9+/]{4})*(?:[A-Za-z0-9+/]{2}==|[A-Za-z0-9+/]{3}=)?$";

        public PasswordGeneratorSpec()
        {
            _passwordGenerator = new PasswordGenerator();
        }

        [Fact]
        public void AutoCreatePassword_GeneratesPasswordOfCorrectLength()
        {
            int length = 10;
            var password = _passwordGenerator.AutoCreatePassword(10);

            Assert.Equal(length, password.Length);
        }

        [Fact]
        public void HashPassword_WithSHA256_ReturnsExpectedFormat()
        {
            string password = "testPassword";
            string hashedPassword = _passwordGenerator.HashPassword(password, HashType.SHA256);

            Assert.Matches(BASE64_REGEX, hashedPassword);
        }

        [Fact]
        public void HashPassword_WithPBKDF2_ReturnsExpectedFormat()
        {
            string password = "testPassword";
            string hashedPassword = _passwordGenerator.HashPassword(password, HashType.PBKDF2);

            Assert.Matches(BASE64_REGEX, hashedPassword);
        }

        [Fact]
        public void VerifyPassword_WithSHA256_ReturnsTrueForCorrectPassword()
        {
            string password = "testPassword";
            string hashedPassword = _passwordGenerator.HashPassword(password, HashType.SHA256);

            bool result = _passwordGenerator.VerifyPassword(password, hashedPassword, HashType.SHA256);
            Assert.True(result);
        }

        [Fact]
        public void VerifyPassword_WithPBKDF2_ReturnsTrueForCorrectPassword()
        {
            string password = "testPassword";
            string hashedPassword = _passwordGenerator.HashPassword(password, HashType.PBKDF2);

            bool result = _passwordGenerator.VerifyPassword(password, hashedPassword, HashType.PBKDF2);
            Assert.True(result);
        }

        [Fact]
        public void VerifyPassword_ReturnsFalseForIncorrectPassword()
        {
            string password = "testPassword";
            string hashedPassword = _passwordGenerator.HashPassword(password, HashType.PBKDF2);

            bool result = _passwordGenerator.VerifyPassword("wrongPassword", hashedPassword, HashType.PBKDF2);
            Assert.False(result);
        }
    }
}