using FluentValidation;
using Verisoft.Applications.BackOffice.Models.PermissionProperty; 

namespace Verisoft.Applications.BackOffice.Validator.PermissionProperty
{
    public class PermissionPropertyEditModelValidator : AbstractValidator<PermissionPropertyEditModel>
    {
        public PermissionPropertyEditModelValidator()
        {
            RuleFor(r => r.NAME)
                .NotNull()
                .WithMessage("Name required.");

            RuleFor(r => r.NAME)
                .Length(0, 100)
                .WithMessage("You max enter 100 character for name.");

            RuleFor(r => r.VALUE)
                .NotNull()
                .WithMessage("value required.");

            RuleFor(r => r.VALUE)
                .Length(0, 5)
                .WithMessage("You max enter 100 character for value.");

            RuleFor(r => r.STATUS)
                .NotNull()
                .WithMessage("Permission property status required.");
        }
    }
}