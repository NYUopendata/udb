using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace OpenData.Areas.Backend.Models
{
    public sealed class FileOperation
    {
        public static bool FileDelete(string FilePath)
        {
            if (File.Exists(FilePath))
            {
                try
                {
                    File.Delete(FilePath);
                }
                catch(IOException  ex)
                {
                    return false;
                }
                return true;
            }
            return false;
        }
    }
}