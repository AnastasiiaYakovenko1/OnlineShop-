using FluentValidation;using Microsoft.AspNetCore.Diagnostics;using Microsoft.AspNetCore.Mvc;using MongoDB.Driver;using Reviews.Domain.Exceptions;
namespace Reviews.WebApi.Errors;
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> log):IExceptionHandler
{
 public async ValueTask<bool> TryHandleAsync(HttpContext http,Exception ex,CancellationToken ct)
 {
  var status=ex switch{NotFoundException=>404,ValidationException=>400,DomainException=>400,ArgumentException=>400,ConflictException=>409,MongoWriteException {WriteError.Category:ServerErrorCategory.DuplicateKey}=>409,MongoConnectionException=>503,MongoException=>400,_=>500};
  log.LogError(ex,"API error mapped to {Status}",status);
  var p=new ProblemDetails{Status=status,Title=status switch{400=>"Bad Request",404=>"Not Found",409=>"Conflict",503=>"Service Unavailable",_=>"Internal Server Error"},Detail=status==500?"Unexpected server error":ex.Message,Instance=http.Request.Path};
  p.Extensions["traceId"]=http.TraceIdentifier;http.Response.StatusCode=status;await http.Response.WriteAsJsonAsync(p,ct);return true;
 }
}
