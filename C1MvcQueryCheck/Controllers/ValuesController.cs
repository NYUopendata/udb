using C1MvcQueryCheck.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;

namespace C1MvcQueryCheck.Controllers
{
    public class JsonContent : HttpContent
    {
        private readonly JToken _value;

        public JsonContent(JToken value)
        {
            _value = value;
            Headers.ContentType = new MediaTypeHeaderValue("application/json");
        }

        protected override Task SerializeToStreamAsync(Stream stream,
            TransportContext context)
        {
            var jw = new JsonTextWriter(new StreamWriter(stream))
            {
                Formatting = Formatting.Indented
            };
            _value.WriteTo(jw);
            jw.Flush();
            return Task.FromResult<object>(null);
        }

        protected override bool TryComputeLength(out long length)
        {
            length = -1;
            return false;
        }
    }

    public class ValuesController : ApiController
    {

        // GET api/values/5
        //[Route("api/GetSysKey/{ID}")]
        public string  GetSysKey(string ID)
        {
            return ProjectEntities.GetsysKey(ID);
        }

        //public string[] GetSysKey(string ID, int Count)
        //{
        //    return ProjectEntities.GetsysKey(ID, Count);

        //}

        public string GetSysKey(string ID, int Count)
        {
            string json = JsonConvert.SerializeObject(ProjectEntities.GetsysKey(ID, Count));
            return json;
            //return new HttpResponseMessage()
            //{
            //    Content = new JsonContent(json)
            //};
            //return ProjectEntities.GetsysKey(ID, Count);

        }

        //public IHttpActionResult GetProduct(int id)
        //{
        //}
    }
}
