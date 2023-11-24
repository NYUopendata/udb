using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helper.Password.Interface
{
    public interface IPasswordGenerator
    {
        string AutoCreatePassword(int length = 8);

        string EncryptPasswordSha256(string password);

        string HashPassword(string password, HashType hashType = HashType.Default);

        bool VerifyPassword(string password, string hashedPassword, HashType hashType);
    }
}