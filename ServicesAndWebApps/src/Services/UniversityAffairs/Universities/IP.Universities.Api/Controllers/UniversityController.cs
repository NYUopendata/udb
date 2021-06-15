using System.Threading;
using System.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IP.Universities.Api.Applications.Queries;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using IP.Universities.Api.ViewModels;
using IP.Universities.Api.Applications.Contracts;

namespace IP.Universities.Api.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class UniversityController : ControllerBase
    {
        private IUniversityQueries _universityQueries;

        private ILogger<UniversityController> _logger;

        public UniversityController(
        IUniversityQueries universityQueries,
        ILogger<UniversityController> logger)
        {
            _universityQueries = universityQueries;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(IEnumerable<UniversityViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUniversity([FromQuery]GetCurrentUniversities request)
        {
            _logger.LogDebug("Debug message Called Get method GetUniversity");
            try
            {
                var universities=await _universityQueries.Query(request);
                if (universities==null |universities.Count()==0)
                {
                    return NoContent();
                }
                return new OkObjectResult(universities.ToArray());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling the query");
                return new BadRequestObjectResult(
                    new {error=ex.Message,stackTrace=ex.StackTrace}
                );
            }
        }
    }
}