using FluentValidation;
using Verisoft.Applications.BackOffice.Models.Currency; 

namespace Verisoft.Applications.BackOffice.Validator.Currency
{
    public class CurrencyEditModelValidator : AbstractValidator<CurrencyEditModel>
    {
        public CurrencyEditModelValidator()
        {
            RuleFor(r => r.NAME)
                .NotNull()
                .WithMessage("Name required.");

            RuleFor(r => r.NAME)
                .Length(0, 100)
                .WithMessage("You max enter 100 character for name.");

            RuleFor(r => r.ALPHABETICCODE)
                .NotNull()
                .WithMessage("Alphebitic code required.");

            RuleFor(r => r.ALPHABETICCODE)
                .Length(0, 3)
                .WithMessage("You max enter 3 character for alphebitic code.");

            RuleFor(r => r.NUMERICCODE)
                .NotNull()
                .WithMessage("Numeric code required.");

            RuleFor(r => r.NUMERICCODE)
                .Length(0, 3)
                .WithMessage("You max enter 3 character for numeric code.");

            RuleFor(c => c.NUMERICCODE)
                .Matches("^[0-9]+$")
                .WithMessage("Numeric code must be numeric.");

            RuleFor(r => r.MINORUNIT)
                .Length(0, 1)
                .WithMessage("You max enter 1 character for minor unit.");

            RuleFor(r => r.STATUS)
                .NotNull()
                .WithMessage("Status required.");
        }
    }
}