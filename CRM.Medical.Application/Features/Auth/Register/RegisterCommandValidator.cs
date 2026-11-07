using CRM.Medical.Application.Features.Users.Constants;
using FluentValidation;

namespace CRM.Medical.Application.Features.Auth.Register;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    // Roles a user can self-select — Admin is excluded (granted only by admins)
    private static readonly IReadOnlySet<string> SelfRegistrableRoles =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            UserRoles.Doctor,
            UserRoles.Patient,
            UserRoles.LabPartner,
            UserRoles.User
        };

    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character.");

        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.City)
            .MaximumLength(100)
            .When(x => x.City is not null);

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(20)
            .When(x => x.PhoneNumber is not null);

        RuleFor(x => x.Role)
            .NotEmpty()
            .Must(r => SelfRegistrableRoles.Contains(r))
            .WithMessage(
                $"Role must be one of: {string.Join(", ", SelfRegistrableRoles)}. " +
                $"'{UserRoles.Admin}' can only be assigned by an administrator.");

        RuleFor(x => x.Age)
            .NotNull().InclusiveBetween(0, 130)
            .When(x => string.Equals(x.Role, UserRoles.Patient, StringComparison.OrdinalIgnoreCase));

        RuleFor(x => x.Gender)
            .NotEmpty().Must(x => x is not null && (x.Equals("male", StringComparison.OrdinalIgnoreCase) || x.Equals("female", StringComparison.OrdinalIgnoreCase)))
            .When(x => string.Equals(x.Role, UserRoles.Patient, StringComparison.OrdinalIgnoreCase));

        RuleFor(x => x.Specialization)
            .NotEmpty().MaximumLength(200)
            .When(x => string.Equals(x.Role, UserRoles.Doctor, StringComparison.OrdinalIgnoreCase));

        RuleFor(x => x.LabName)
            .NotEmpty().MaximumLength(300)
            .When(x => string.Equals(x.Role, UserRoles.LabPartner, StringComparison.OrdinalIgnoreCase));
    }
}
