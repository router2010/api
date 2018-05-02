using FluentValidation;
using Verisoft.Applications.BackOffice.Models.Constant; 

namespace Verisoft.Applications.BackOffice.Validator.Constant
{
    public class ConstantEditModelValidator : AbstractValidator<ConstantEditModel>
    {
        public ConstantEditModelValidator()
        {
            RuleFor(r => r.CONSTANT_NAME)
                .NotNull()
                .WithMessage("Constant name required.");

            RuleFor(r => r.CONSTANT_NAME)
                .Length(0, 32)
                .WithMessage("You max enter 32 character for constant name.");

            RuleFor(r => r.CONSTANT_DISPLAY)
                .NotNull()
                .WithMessage("Parametre Name required.");

            RuleFor(r => r.CONSTANT_DISPLAY)
                .Length(0, 100)
                .WithMessage("You max enter 100 character parameter name.");

            RuleFor(r => r.DISPLAYORDER)
                .NotNull()
                .WithMessage("Display order required.");

            RuleFor(r => r.STATUS)
                .NotNull()
                .WithMessage("Status required.");
        }
    }
}