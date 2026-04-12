using FluentValidation;

namespace InnoclinicProfiles.Application.UseCases.Profiles.Commands.CreateOffice;

public class CreateOfficeCommandValidator : AbstractValidator<CreateGeneralProfileCommand>
{
    public CreateOfficeCommandValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(60).WithMessage("Name must not exceed 60 symbols.");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required.")
            .MaximumLength(200).WithMessage("Address must not exceed 200 symbols.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .MaximumLength(30).WithMessage("Phone number must not exceed 30 symbols.");
    }
}
