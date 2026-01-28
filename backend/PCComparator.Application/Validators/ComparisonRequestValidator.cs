using FluentValidation;
using PCComparator.Application.DTOs.Requests;

namespace PCComparator.Application.Validators;

public class ComparisonRequestValidator : AbstractValidator<ComparisonRequest>
{
    public ComparisonRequestValidator()
    {
        RuleFor(x => x.Equipment1Id)
            .GreaterThan(0).WithMessage("Equipment 1 ID must be greater than 0.");

        RuleFor(x => x.Equipment2Id)
            .GreaterThan(0).WithMessage("Equipment 2 ID must be greater than 0.");

        RuleFor(x => x)
            .Must(x => x.Equipment1Id != x.Equipment2Id)
            .WithMessage("Equipment IDs must be different.");
    }
}
