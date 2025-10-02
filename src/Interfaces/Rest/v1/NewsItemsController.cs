using Co.Edu.Unimagdalena.RSS.Application.NewsItems.Commands.CreateNewsItem;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Co.Edu.Unimagdalena.RSS.Interfaces.Rest.v1
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class NewsItemsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public NewsItemsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = "Publisher")]
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] CreateNewsItemCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
