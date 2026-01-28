using FluentAssertions;
using FluentValidation.TestHelper;
using PCComparator.Application.DTOs.Requests;
using PCComparator.Application.Validators;
using PCComparator.Domain.Enums;

namespace PCComparator.Tests.Validators;

public class CreateEquipmentRequestValidatorTests
{
    private readonly CreateEquipmentRequestValidator _sut = new();

    private static CreateEquipmentRequest CreateValidRequest() => new(
        RAMValue: 16,
        RAMUnit: RAMUnit.GB,
        StorageValue: 512,
        StorageUnit: StorageUnit.GB,
        StorageType: StorageType.SSD,
        USB2Count: 2,
        USB3Count: 2,
        USBCCount: 1,
        WeightValue: 5,
        WeightUnit: WeightUnit.Kg,
        PSUWatts: 500,
        ProcessorName: "Intel Core i7-12700K",
        GraphicsCardName: "NVIDIA RTX 3070"
    );

    [Fact]
    public void ValidRequest_NoErrors()
    {
        var result = _sut.TestValidate(CreateValidRequest());
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void RAMValue_Zero_HasError()
    {
        var request = CreateValidRequest() with { RAMValue = 0 };
        var result = _sut.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.RAMValue);
    }

    [Fact]
    public void RAMValue_Negative_HasError()
    {
        var request = CreateValidRequest() with { RAMValue = -1 };
        var result = _sut.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.RAMValue);
    }

    [Fact]
    public void USB2Count_Negative_HasError()
    {
        var request = CreateValidRequest() with { USB2Count = -1 };
        var result = _sut.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.USB2Count);
    }

    [Fact]
    public void USB3Count_Negative_HasError()
    {
        var request = CreateValidRequest() with { USB3Count = -1 };
        var result = _sut.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.USB3Count);
    }

    [Fact]
    public void USBCCount_Negative_HasError()
    {
        var request = CreateValidRequest() with { USBCCount = -1 };
        var result = _sut.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.USBCCount);
    }

    [Fact]
    public void ProcessorName_Empty_HasError()
    {
        var request = CreateValidRequest() with { ProcessorName = "" };
        var result = _sut.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.ProcessorName);
    }

    [Fact]
    public void ProcessorName_ExceedsMaxLength_HasError()
    {
        var request = CreateValidRequest() with { ProcessorName = new string('A', 201) };
        var result = _sut.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.ProcessorName);
    }

    [Fact]
    public void GraphicsCardName_Empty_HasError()
    {
        var request = CreateValidRequest() with { GraphicsCardName = "" };
        var result = _sut.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.GraphicsCardName);
    }

    [Fact]
    public void StorageValue_Zero_HasError()
    {
        var request = CreateValidRequest() with { StorageValue = 0 };
        var result = _sut.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.StorageValue);
    }

    [Fact]
    public void WeightValue_Zero_HasError()
    {
        var request = CreateValidRequest() with { WeightValue = 0 };
        var result = _sut.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.WeightValue);
    }

    [Fact]
    public void PSUWatts_Zero_HasError()
    {
        var request = CreateValidRequest() with { PSUWatts = 0 };
        var result = _sut.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.PSUWatts);
    }
}
