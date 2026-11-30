using FluentValidation;
using Reviews.Domain.Interfaces;

namespace Reviews.Application.Reviews.Commands.CreateReview;

public sealed class CreateReviewCommandValidator : AbstractValidator<CreateReviewCommand>
{
    public CreateReviewCommandValidator(IReviewRepository reviews)
    {
        RuleFor(x => x.ProductId).NotEmpty().MaximumLength(100);
        RuleFor(x => x.CustomerId).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Rating).InclusiveBetween(1, 5);
        RuleFor(x => x.Text).NotEmpty().MaximumLength(3000);
        RuleFor(x => x.ProductName).NotEmpty();
        RuleFor(x => x.PriceAtReview).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Category).NotEmpty();

        // Async database rule: prevents a customer from reviewing the same product twice.
        RuleFor(x => x).MustAsync(async (command, cancellationToken) =>
                !await reviews.ExistsAsync(command.ProductId, command.CustomerId, cancellationToken))
            .WithMessage("This customer has already reviewed this product.");
    }
}
