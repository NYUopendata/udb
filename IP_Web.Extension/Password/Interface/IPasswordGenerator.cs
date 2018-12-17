using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Extension.Password.Interface
{
    public interface IPasswordGenerator
    {
        string GetRandomPassword(int length);

        //string AutoCreatePassword();

        //string EncryptPassWordSha256(string Password);
    }
}