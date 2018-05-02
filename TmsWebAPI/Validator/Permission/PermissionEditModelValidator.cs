using FluentValidation;
using Verisoft.Applications.BackOffice.Models.Permission; 

namespace Verisoft.Applications.BackOffice.Validator.Permission
{
    public class PermissionEditModelValidator : AbstractValidator<PermissionEditModel>
    {
        public PermissionEditModelValidator()
        {
            RuleFor(r => r.NAME)
                .NotNull()
                .WithMessage("Name required.");

            RuleFor(r => r.NAME)
                .Length(0, 100)
                .WithMessage("You max enter 100 character for name.");

            RuleFor(r => r.DISPLAYORDER)
                .NotNull()
                .WithMessage("Display order required.");

            RuleFor(r => r.STATUS)
                .NotNull()
                .WithMessage("Status required.");
        }
    }
}