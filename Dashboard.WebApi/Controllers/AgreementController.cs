using Dashboard.Application.Commands.Agreement;
using Dashboard.Application.Dtos.Agreement;
using Dashboard.Application.Parameters;
using Dashboard.Application.Queries.Agreement;
using Dashboard.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dashboard.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgreementController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AgreementController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAgreement([FromBody] FullAgreementDto model)
        {
            var command = new CreateAgreementCommand { AgreementDto = model };
            var result = await _mediator.Send(command);
            
            if (result.Succeeded)
            {
                return Ok(result);
            }
            
            return BadRequest(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAgreementById(int id, [FromQuery] int step)
        {
            var query = new GetAgreementByIdQuery { AgreementId = id, Step = step };
            var result = await _mediator.Send(query);
            
            if (result.Succeeded)
            {
                return Ok(result);
            }
            
            return BadRequest(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAgreements([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var requestParameter = new RequestParameter(pageNumber, pageSize);
            var query = new GetAllAgreementsQuery { RequestParameter = requestParameter };
            var result = await _mediator.Send(query);
            
            if (result.Succeeded)
            {
                return Ok(result);
            }
            
            return BadRequest(result);
        }
    }
}
