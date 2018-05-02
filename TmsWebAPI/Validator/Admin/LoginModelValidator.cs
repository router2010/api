using FluentValidation;
using Verisoft.Applications.BackOffice.Models.Admin;

namespace Verisoft.Applications.BackOffice.Validator.Admin
{
    public class LoginModelValidator : AbstractValidator<LoginModel>
    {
        public LoginModelValidator()
        {
            RuleFor(r => r.USERNAME)
                .NotNull()
                .WithMessage("Username required.");

            RuleFor(r => r.PASSWORD)
                .NotNull()
                .WithMessage("Password required.");
        }
    }
}