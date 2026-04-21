using System.Globalization;
using System.Text.RegularExpressions;
using FluentValidation;
using UserService.Models;

namespace UserService.Validators;

public class CreateUserValidator : AbstractValidator<CreateUserRequest>
{
    private static readonly Regex EmailRegex = new(
        @"^[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[a-zA-Z]{2,}$",
        RegexOptions.Compiled);

    // Thai mobile phone: starts with 0, 9 or 10 digits total
    private static readonly Regex PhoneRegex = new(
        @"^0\d{8,9}$",
        RegexOptions.Compiled);

    public CreateUserValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First Name is required")
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last Name is required")
            .MaximumLength(100);

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Please provide a valid Email")
            .Must(v => EmailRegex.IsMatch(v)).WithMessage("Please provide a valid Email");

        RuleFor(x => x.Phone)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Please provide a valid Phone")
            .Must(v => PhoneRegex.IsMatch(v)).WithMessage("Please provide a valid Phone");

        RuleFor(x => x.BirthDay)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Please provide a valid Birth Day")
            .Must(BeValidDate).WithMessage("Please provide a valid Birth Day (dd/MM/yyyy)");

        RuleFor(x => x.Occupation)
            .NotEmpty().WithMessage("Please select any Occupation")
            .MaximumLength(100);

        RuleFor(x => x.Sex)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Sex is required")
            .Must(v => v == "Male" || v == "Female").WithMessage("Sex must be Male or Female");

        RuleFor(x => x.ProfileBase64)
            .NotEmpty().WithMessage("Please select any profile");
    }

    private static bool BeValidDate(string value) =>
        DateOnly.TryParseExact(
            value,
            "dd/MM/yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out _);
}
