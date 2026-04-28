using FluentValidation;

namespace InnoclinicProfiles.Application.UseCases.PatientProfiles.Commands.CreatePatientProfile;

public class CreatePatientProfileCommandValidator : AbstractValidator<CreatePatientProfileCommand>
{
    public CreatePatientProfileCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name should not be empty.")
            .MaximumLength(50).WithMessage("First name must not exceed 50 symbols.");

        RuleFor(x => x.MiddleName)
            .NotEmpty().WithMessage("Middle name should not be empty.")
            .MaximumLength(50).WithMessage("Middle name must not exceed 50 symbols.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name should not be empty.")
            .MaximumLength(50).WithMessage("Last name must not exceed 50 symbols.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .MaximumLength(200).WithMessage("Address must not exceed 200 symbols.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .MaximumLength(30).WithMessage("Phone number must not exceed 30 symbols.");

        RuleFor(x => x.DateOfBirth)
            .GreaterThan(new DateTimeOffset(1900, 1, 1, 0, 0, 0, 0, new TimeSpan(1, 0, 0)))
            .WithMessage("Date of birth cannot be less than 1/1/1900");
    }
}