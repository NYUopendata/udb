using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Tool
{
    public class DictService
    {
        public static List<string> EngDictList()
        {
            string currentPath = System.IO.Directory.GetCurrentDirectory();
            string dictPath = $"{currentPath}/Dictionaries/en.dict";

            // FileStream objFsDict = new FileStream($"{currentPath}/Dictionaries/en_us.dic", FileMode.Open);
            // BinaryReader objBrDict = new BinaryReader(objFsDict);
            List<string> usDictList = new List<string>();
            using (FileStream fs = File.OpenRead(dictPath))
            {
                byte[] b = new byte[1024];
                UTF8Encoding uTF8Encoding = new UTF8Encoding(true);
                while (fs.Read(b, 0, b.Length) > 0)
                {
                    usDictList.Add(uTF8Encoding.GetString(b));
                    //Console.WriteLine(uTF8Encoding.GetString(b));
                }
            }
            return usDictList;
        }
    }
}
