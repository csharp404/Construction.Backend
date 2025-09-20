using Dashboard.Application.Dtos.LookupDto;
using Dashboard.Application.Features.Lookup.Query;
using Dashboard.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dashboard.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LookupController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpGet("{lookupName}")]
        public async Task<IActionResult> GetAllLookups(string lookupName)
        {
            var query = new GetAllLookupsRequestQuery(lookupName);
            var result = await _mediator.Send(query);
            
            if (result.Succeeded)
            {
                return Ok(result);
            }
            
            return BadRequest(result);
        }
    }
}
