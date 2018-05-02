using FluentValidation;
using Verisoft.Applications.BackOffice.Models.CAPublicKey; 

namespace Verisoft.Applications.BackOffice.Validator.CAPublicKey
{
    public class CAPublicKeyEditModelValidator : AbstractValidator<CAPublicKeyEditModel>
    {
        public CAPublicKeyEditModelValidator()
        {
            RuleFor(r => r.NAME)
                .NotNull()
                .WithMessage("Name required.");

            RuleFor(r => r.NAME)
                .Length(0, 50)
                .WithMessage("You max enter 50 character for name.");

            RuleFor(r => r.CAPK_RID)
                .NotNull()
                .WithMessage("RID required.");

            RuleFor(r => r.CAPK_RID)
                .Length(0, 10)
                .WithMessage("You max enter 10 character for RID.");

            RuleFor(r => r.CAPK_INDEX)
                .NotNull()
                .WithMessage("Key Index required.");

            RuleFor(r => r.CAPK_INDEX)
                .Length(0, 2)
                .WithMessage("You max enter 2 character for key index.");

            RuleFor(r => r.CAPK_ALGORITHM_INDICATOR)
                .NotNull()
                .WithMessage("Key Algorithm Indicator required.");

            RuleFor(r => r.CAPK_ALGORITHM_INDICATOR)
                .Length(0, 2)
                .WithMessage("You max enter 2 character for key algorithm indicator.");

            RuleFor(r => r.CAPK_MODULUS)
                .NotNull()
                .WithMessage("Modulus required.");

            RuleFor(r => r.CAPK_MODULUS)
                .Length(0, 600)
                .WithMessage("You max enter 600 character for modulus.");

            RuleFor(r => r.CAPK_EXPONENT)
                .NotNull()
                .WithMessage("Exponent required.");

            RuleFor(r => r.CAPK_EXPONENT)
                .Length(0, 6)
                .WithMessage("You max enter 6 character for exponent.");

            RuleFor(r => r.CAPK_CHECKSUM)
                .NotNull()
                .WithMessage("Hash Value(Checksum) required.");

            RuleFor(r => r.CAPK_CHECKSUM)
                .Length(0, 40)
                .WithMessage("You max enter 40 character for hash value(Checksum).");

            RuleFor(r => r.CAPK_HASH_ALGORITHM_INDICATOR)
                .NotNull()
                .WithMessage("Hash Algorithm Indicator required.");

            RuleFor(r => r.CAPK_HASH_ALGORITHM_INDICATOR)
                .Length(0, 2)
                .WithMessage("You max enter 2 character for hash algorithm indicator");

            RuleFor(r => r.STATUS)
                .NotNull()
                .WithMessage("Status required.");
        }
    }
}