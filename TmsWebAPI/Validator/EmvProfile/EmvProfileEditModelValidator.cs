using FluentValidation;
using Verisoft.Applications.BackOffice.Models.EmvProfile;

namespace Verisoft.Applications.BackOffice.Validator.EmvProfile
{
    public class EmvProfileEditModelValidator : AbstractValidator<EmvProfileEditModel>
    {
        public EmvProfileEditModelValidator()
        {
            RuleFor(r => r.NAME)
                .NotNull()
                .WithMessage("Name required.");

            RuleFor(r => r.NAME)
                .Length(0, 50)
                .WithMessage("You max enter 50 character for name.");

            RuleFor(r => r.AID_TERMINAL)
                .NotNull()
                .WithMessage("AID Terminal required.");

            RuleFor(r => r.AID_TERMINAL)
                .Length(10, 32)
                .WithMessage("You min 10 and max enter 32 character for AID Terminal.");

            RuleFor(r => r.TERMINAL_TYPE)
                .NotNull()
                .WithMessage("Terminal type required.");

            RuleFor(r => r.TERMINAL_TYPE)
                .Length(2, 2)
                .WithMessage("You must 2 character for Terminal type.");

            RuleFor(r => r.TERMINAL_CAPABILITIES)
                .NotNull()
                .WithMessage("Terminal capabilities required.");

            RuleFor(r => r.TERMINAL_CAPABILITIES)
                .Length(6, 6)
                .WithMessage("You must enter 6 character for Terminal capabilities.");

            RuleFor(r => r.ADDITIONAL_TERMINAL_CAPABILITIES)
                .NotNull()
                .WithMessage("Additional terminal capabilities required.");

            RuleFor(r => r.ADDITIONAL_TERMINAL_CAPABILITIES)
                .Length(10, 10)
                .WithMessage("You must 10 character for Additional terminal capabilities.");

            RuleFor(r => r.TERMINAL_COUNTRY_CODE)
                .NotNull()
                .WithMessage("Terminal country code required.");

            RuleFor(r => r.TERMINAL_COUNTRY_CODE)
                .Length(4, 4)
                .WithMessage("You must 4 character for terminal country code.");

            RuleFor(r => r.TRANSACTION_CURRENCY_CODE)
                .NotNull()
                .WithMessage("Transaction currency code required.");

            RuleFor(r => r.TRANSACTION_CURRENCY_CODE)
                .Length(0, 4)
                .WithMessage("You max enter 4 character for transaction currency code.");

            RuleFor(r => r.TRANSACTION_CURRENCY_EXPONENT)
                .NotNull()
                .WithMessage("Transaction currency exponent required.");

            RuleFor(r => r.TRANSACTION_CURRENCY_EXPONENT)
                .Length(2, 2)
                .WithMessage("You must 2 character for transaction currency Exponent.");

            RuleFor(r => r.THRESHOLD_VALUE_FOR_BIASED_RANDOM_SELECTION)
                .NotNull()
                .WithMessage("Threshold value for biased random selection required.");

            RuleFor(r => r.THRESHOLD_VALUE_FOR_BIASED_RANDOM_SELECTION)
                .Length(0, 8)
                .WithMessage("You max enter 8 character for threshold value for biased random selection.");

            RuleFor(r => r.DDOL)
                .NotNull()
                .WithMessage("Threshold value for biased random selection required.");

            RuleFor(r => r.DDOL)
                .Length(0, 38)
                .WithMessage("You max enter 38 character for DDOL.");

            RuleFor(r => r.TDOL)
                .Length(0, 38)
                .WithMessage("You max enter 38 character for TDOL.");

            RuleFor(r => r.MAX_TARGET_PERC_USED_FOR_BIASED_RANDOM_SEL)
                .NotNull()
                .WithMessage("Max target perc. used for biased random sel. required.");

            RuleFor(r => r.MAX_TARGET_PERC_USED_FOR_BIASED_RANDOM_SEL)
                .Length(0, 2)
                .WithMessage("You max enter 2 character for max target perc. used for biased random sel.");

            RuleFor(r => r.TARGET_PERC_USED_FOR_RANDOM_SELECTION)
                .NotNull()
                .WithMessage("Target perc. used for random selection required.");

            RuleFor(r => r.TARGET_PERC_USED_FOR_RANDOM_SELECTION)
                .Length(0, 2)
                .WithMessage("You max enter 2 character for Target perc. used for random selection.");

            RuleFor(r => r.TAC_DEFAULT)
                .NotNull()
                .WithMessage("TAC - Default required.");

            RuleFor(r => r.TAC_DEFAULT)
                .Length(10, 10)
                .WithMessage("You min 10 and max enter 10 character for TAC - Default.");

            RuleFor(r => r.TAC_DENIAL)
                .NotNull()
                .WithMessage("TAC - Denial required.");

            RuleFor(r => r.TAC_DENIAL)
                .Length(10, 10)
                .WithMessage("You min 10 and max enter 10 character for TAC - Denial.");

            RuleFor(r => r.TAC_ONLINE)
                .NotNull()
                .WithMessage("TAC - Online required.");

            RuleFor(r => r.TAC_ONLINE)
                .Length(10, 10)
                .WithMessage("You min 10 and max enter 10 character for TAC - Online.");

            RuleFor(r => r.TERMINAL_APPLICATION_VERSION_NUMBER)
                .NotNull()
                .WithMessage("Terminal application version number required.");

            RuleFor(r => r.TERMINAL_APPLICATION_VERSION_NUMBER)
                .Length(4, 4)
                .WithMessage("You min 4 and max enter 4 character for Terminal application version number.");

            RuleFor(r => r.EMV_TERMINAL_FLOOR_LIMIT)
                .NotNull()
                .WithMessage("EMV terminal floor limit required.");

            //RuleFor(r => r.EMV_TERMINAL_FLOOR_LIMIT)
            //    .Length(8, 8)
            //    .WithMessage("You min 8 and max enter 8 character for EMV terminal floor limit.");

            RuleFor(r => r.APPLICATION_SELECTION_INDICATOR)
                .NotNull()
                .WithMessage("Application selection indicator required.");

            RuleFor(r => r.APPLICATION_SELECTION_INDICATOR)
                .Length(0, 2)
                .WithMessage("You max enter 2 character for application selection indicator.");

            RuleFor(r => r.STATUS)
                .NotNull()
                .WithMessage("Status required.");
        }
    }
}