using Dashboard.Application.Commands.Attachment;
using Dashboard.Application.Dtos;
using Dashboard.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dashboard.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttachmentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AttachmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAttachmentById(int id)
        {
            var command = new GetAttachmentByIdCommand { Id = id };
            var result = await _mediator.Send(command);
            
            if (result.Succeeded)
            {
                return Ok(result);
            }
            
            return BadRequest(result);
        }

        [HttpGet("agreement/{agreementId}")]
        public async Task<IActionResult> GetAttachmentsByAgreementId(int agreementId)
        {
            var command = new GetAttachmentsByAgreementIdCommand { AgreementId = agreementId };
            var result = await _mediator.Send(command);
            
            if (result.Succeeded)
            {
                return Ok(result);
            }
            
            return BadRequest(result);
        }

        [HttpGet("{id}/download")]
        public async Task<IActionResult> DownloadAttachment(int id)
        {
            var command = new DownloadAttachmentCommand { Id = id };
            var result = await _mediator.Send(command);
            
            if (result.Succeeded && result.Data != null)
            {
                return File(result.Data.FileContent, result.Data.ContentType, result.Data.FileName);
            }
            
            return BadRequest(result);
        }
    }
}
