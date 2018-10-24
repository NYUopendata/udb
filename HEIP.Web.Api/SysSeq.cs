using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace HEIP.Web.Api
{
    public class SysSeq
    {
        private HttpWebRequest Request;
        private string Url = "http://140.125.243.77/api/Values";

        public SysSeq()
        {
            Request = WebRequest.Create(Url) as HttpWebRequest;
        }

        /// <summary>
        /// 取得系統唯一識別碼
        /// </summary>
        /// <param name="ID">系統識別碼代號</param>
        /// <returns>字串</returns>
        public string GetSysKey(string ID)
        {
            string result = null;
            HttpWebRequest request = WebRequest.Create(string.Format(@"http://140.125.243.77/api/Values/GetSysKey?ID={0}", ID)) as HttpWebRequest;
            using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
            {
                StreamReader reader = new StreamReader(response.GetResponseStream());
                result = reader.ReadToEnd().Replace('"', ' ').Trim();
            }

            return result;
        }

        /// <summary>
        /// 取得系統唯一識別碼清單
        /// </summary>
        /// <param name="ID">系統識別碼代號</param>
        /// <param name="Count">數目</param>
        /// <returns>陣列</returns>
        public string[] GetSysKey(string ID, int Count)
        {
            HttpWebRequest request = WebRequest.Create(string.Format(@"http://140.125.243.77/api/Values/GetSysKey?ID={0}&COUNT={1}", ID, Count)) as HttpWebRequest;
            string[] Syskey;
            request.ContentType = "application/json";
            using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
            {
                StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                var keys = JsonConvert.DeserializeObject<JArray>(reader.ReadToEnd().Trim('"').Replace(@"\", string.Empty));
                Syskey = keys.Select(jv => (string)jv).ToArray();
            }

            return Syskey;
        }

        public string TEST(string ID, int Count)
        {
            string result = null;
            var serializer = new JavaScriptSerializer();
            var jsonText = serializer.Serialize(string.Format(@"GetSysKey?ID={0}&COUNT={1}", "", ""));
            var jsonBytes = Encoding.UTF8.GetBytes(jsonText);
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create("http://140.125.243.77/api/Values");
            request.Method = WebRequestMethods.Http.Post;
            request.ContentType = "application/json";
            request.ContentLength = jsonBytes.Length;

            using (var requestStream = request.GetRequestStream())
            {
                requestStream.Write(jsonBytes, 0, jsonBytes.Length);
                requestStream.Flush();
            }

            using (var response = (HttpWebResponse)request.GetResponse())
            {
                using (var stream = response.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    result = reader.ReadToEnd();
                }
            }

            return result;
        }
    }
}