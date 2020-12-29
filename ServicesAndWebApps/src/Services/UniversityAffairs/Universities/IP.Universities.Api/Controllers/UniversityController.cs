using System.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IP.Universities.Api.Applications.Queries;
using IP.Universities.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using IP.Universities.Api.Applications;
using IP.Universities.Api.Applications.Queries.GetUniversities;

namespace IP.Universities.Api.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class UniversityController : ControllerBase
    {
        private IUniversityQueries _universityQueries;
        public UniversityController(IUniversityQueries universityQueries)
        {
            _universityQueries=universityQueries;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(IEnumerable<UniversityViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<UniversityViewModel>>> GetUniversity([FromQuery]GetUniversitiesQuery query)
        {
            var universities = await _universityQueries.GetCurrentUniversitiesAsync();
            if (universities.Count()==0)
            {
                return NotFound();
            }
            return universities.ToArray();
        }
    }
}