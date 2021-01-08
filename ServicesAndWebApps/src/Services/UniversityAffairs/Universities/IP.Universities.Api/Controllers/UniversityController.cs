using System.Threading;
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
using IP.Universities.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace IP.Universities.Api.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class UniversityController : ControllerBase
    {
        private IUniversityQueries _universityQueries;

        private ILogger<UniversityController> _logger;

        private IUniversityRepository _university;
        public UniversityController(
        IUniversityQueries universityQueries,
        IUniversityRepository university,
        ILogger<UniversityController> logger)
        {
            _universityQueries = universityQueries;
            _university = university;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(IEnumerable<UniversityViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<UniversityViewModel>>> GetUniversity([FromQuery]GetUniversitiesQuery query)
        {
            _logger.LogDebug("Debug message Called Get method GetUniversity");
            GetUniversityQueryHandler handler = new GetUniversityQueryHandler(_university);
            IEnumerable<UniversityViewModel> universities;
            try
            {
                universities=await handler.Handle(query,CancellationToken.None);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw ex;
            }

            // var universities = await _universityQueries.GetCurrentUniversitiesAsync();
            if (universities==null |universities.Count()==0)
            {
                return NotFound();
            }
            return universities.ToArray();
        }
    }
}