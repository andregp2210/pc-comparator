using FluentAssertions;
using FluentValidation.TestHelper;
using PCComparator.Application.DTOs.Requests;
using PCComparator.Application.Validators;

namespace PCComparator.Tests.Validators;

public class ComparisonRequestValidatorTests
{
    private readonly ComparisonRequestValidator _sut = new();

    [Fact]
    public void ValidIds_NoErrors()
    {
        var request = new ComparisonRequest(1, 2);
        var result = _sut.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void SameIds_HasError()
    {
        var request = new ComparisonRequest(1, 1);
        var result = _sut.TestValidate(request);
        result.ShouldHaveAnyValidationError()
            .WithErrorMessage("Equipment IDs must be different.");
    }

    [Fact]
    public void Equipment1Id_Zero_HasError()
    {
        var request = new ComparisonRequest(0, 2);
        var result = _sut.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Equipment1Id);
    }

    [Fact]
    public void Equipment2Id_Negative_HasError()
    {
        var request = new ComparisonRequest(1, -1);
        var result = _sut.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Equipment2Id);
    }

    [Fact]
    public void BothIdsZero_HasErrors()
    {
        var request = new ComparisonRequest(0, 0);
        var result = _sut.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Equipment1Id);
        result.ShouldHaveValidationErrorFor(x => x.Equipment2Id);
    }
}
