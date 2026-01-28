using FluentValidation;

namespace PCComparator.Application.Features.Equipment.Commands.UpdateEquipment;

public class UpdateEquipmentCommandValidator : AbstractValidator<UpdateEquipmentCommand>
{
    public UpdateEquipmentCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Equipment ID must be greater than 0.");

        RuleFor(x => x.RAMValue)
            .GreaterThan(0).WithMessage("RAM value must be greater than 0.");

        RuleFor(x => x.RAMUnit)
            .IsInEnum().WithMessage("Invalid RAM unit.");

        RuleFor(x => x.StorageValue)
            .GreaterThan(0).WithMessage("Storage value must be greater than 0.");

        RuleFor(x => x.StorageUnit)
            .IsInEnum().WithMessage("Invalid storage unit.");

        RuleFor(x => x.StorageType)
            .IsInEnum().WithMessage("Invalid storage type.");

        RuleFor(x => x.USB2Count)
            .GreaterThanOrEqualTo(0).WithMessage("USB 2.0 count cannot be negative.");

        RuleFor(x => x.USB3Count)
            .GreaterThanOrEqualTo(0).WithMessage("USB 3.0 count cannot be negative.");

        RuleFor(x => x.USBCCount)
            .GreaterThanOrEqualTo(0).WithMessage("USB-C count cannot be negative.");

        RuleFor(x => x.WeightValue)
            .GreaterThan(0).WithMessage("Weight value must be greater than 0.");

        RuleFor(x => x.WeightUnit)
            .IsInEnum().WithMessage("Invalid weight unit.");

        RuleFor(x => x.PSUWatts)
            .GreaterThan(0).WithMessage("PSU watts must be greater than 0.");

        RuleFor(x => x.ProcessorName)
            .NotEmpty().WithMessage("Processor name is required.")
            .MaximumLength(200).WithMessage("Processor name cannot exceed 200 characters.");

        RuleFor(x => x.GraphicsCardName)
            .NotEmpty().WithMessage("Graphics card name is required.")
            .MaximumLength(200).WithMessage("Graphics card name cannot exceed 200 characters.");
    }
}
