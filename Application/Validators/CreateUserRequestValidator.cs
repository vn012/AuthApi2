using Application.DTOs.Users.Requests;
using FluentValidation;

namespace Application.Validators;

public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.ColaboradorId).GreaterThan(0);
        RuleFor(x => x.Username).NotEmpty().MinimumLength(3).MaximumLength(100);
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
        RuleFor(x => x.PasswordHash).NotEmpty().MaximumLength(256);
        RuleFor(x => x.PasswordSalt).MaximumLength(256).When(x => !string.IsNullOrWhiteSpace(x.PasswordSalt));
    }
}
