using FluentValidation;using MediatR;
namespace Reviews.Application.Common.Behaviors;
public sealed class ValidationBehavior<TRequest,TResponse>(IEnumerable<IValidator<TRequest>> validators):IPipelineBehavior<TRequest,TResponse> where TRequest:notnull
{public async Task<TResponse> Handle(TRequest request,RequestHandlerDelegate<TResponse> next,CancellationToken ct){var context=new ValidationContext<TRequest>(request);var results=await Task.WhenAll(validators.Select(v=>v.ValidateAsync(context,ct)));var errors=results.SelectMany(x=>x.Errors).Where(x=>x is not null).ToList();if(errors.Count>0)throw new ValidationException(errors);return await next();}}
