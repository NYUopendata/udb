using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IP.Universities.Api.Applications.Queries;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IP.Universities.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UniversityController : ControllerBase
    {
        private IUniversityQueries _universityQueries;
        public UniversityController(IUniversityQueries universityQueries)
        {
            _universityQueries=universityQueries;
        }
    }
}