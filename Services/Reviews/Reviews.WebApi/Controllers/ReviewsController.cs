using MediatR;using Microsoft.AspNetCore.Mvc;using Reviews.Application.Reviews.Commands.CreateReview;using Reviews.Application.Reviews.Commands.UpdateReview;using Reviews.Application.Reviews.Commands.DeleteReview;using Reviews.Application.Reviews.Queries.GetReviewById;using Reviews.Application.Reviews.Queries.GetReviewsList;
namespace Reviews.WebApi.Controllers;
[ApiController][Route("api/reviews")]
public sealed class ReviewsController(ISender mediator):ControllerBase
{
 [HttpGet] public async Task<IActionResult> GetList([FromQuery]string? productId,[FromQuery]int page=1,[FromQuery]int pageSize=20,CancellationToken ct=default)=>Ok(await mediator.Send(new GetReviewsListQuery(productId,page,pageSize),ct));
 [HttpGet("{id}")] public async Task<IActionResult> GetById(string id,CancellationToken ct){var x=await mediator.Send(new GetReviewByIdQuery(id),ct);Response.Headers.ETag=$"\"{x.Version}\"";return Ok(x);}
 [HttpPost] public async Task<IActionResult> Create(CreateReviewCommand command,CancellationToken ct){var id=await mediator.Send(command,ct);return CreatedAtAction(nameof(GetById),new{id},new{id});}
 [HttpPut("{id}")] public async Task<IActionResult> Update(string id,UpdateReviewBody body,CancellationToken ct){var v=ReadVersion();await mediator.Send(new UpdateReviewCommand(id,v,body.Rating,body.Text),ct);return NoContent();}
 [HttpDelete("{id}")] public async Task<IActionResult> Delete(string id,CancellationToken ct){await mediator.Send(new DeleteReviewCommand(id,ReadVersion()),ct);return NoContent();}
 private int ReadVersion(){var value=Request.Headers.IfMatch.ToString().Trim('"');if(!int.TryParse(value,out var version))throw new ArgumentException("Send If-Match header with the current version");return version;}
}
public sealed record UpdateReviewBody(int Rating,string Text);
