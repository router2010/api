using FluentValidation;
using Verisoft.Applications.BackOffice.Models.TerminalAcquirer; 

namespace Verisoft.Applications.BackOffice.Validator.TerminalAcquirer
{
    public class TerminalAcquirerEditModelValidator : AbstractValidator<TerminalAcquirerEditModel>
    {
        public TerminalAcquirerEditModelValidator()
        {
            RuleFor(r => r.TERMINAL_ID)
                .NotNull()
                .WithMessage("Terminal ID required.");

            RuleFor(r => r.ACQUIRER_ID)
                .NotNull()
                .WithMessage("Acquirer required.");

            RuleFor(r => r.ACQUIRER_TERMINAL_CODE)
                .NotEmpty()
                .WithMessage("Terminal ID required.");

            RuleFor(r => r.ACQUIRER_TERMINAL_CODE)
                .Length(0, 8)
                .WithMessage("You max enter 8 character for terminal ID.");

            RuleFor(r => r.ACQUIRER_MERCHANT_NO)
                .NotEmpty()
                .WithMessage("Merchant no.");

            RuleFor(r => r.ACQUIRER_MERCHANT_NO)
                .Length(0, 15)
                .WithMessage("You max enter 15 character for merchant No.");

            RuleFor(r => r.BRAND_SHARE)
                .NotNull()
                .WithMessage("Brand required.");

            RuleFor(r => r.RECEIPT_CODE)
                .NotEmpty()
                .WithMessage("Receipt code required.");

            RuleFor(r => r.RECEIPT_CODE)
                .Length(0, 2)
                .WithMessage("You max enter 2 character for receipt code.");

            RuleFor(r => r.MERCHANT_SLIP_NAME)
                .NotEmpty()
                .WithMessage("Slip name required.");

            RuleFor(r => r.MERCHANT_SLIP_NAME)
                .Length(0, 40)
                .WithMessage("You max enter 40 character for slip name.");

            RuleFor(r => r.MERCHANT_SLIP_ADDRESS)
                .NotEmpty()
                .WithMessage("Slip address required.");

            RuleFor(r => r.MERCHANT_SLIP_ADDRESS)
                .Length(0, 164)
                .WithMessage("You max enter 164 character for slip address.");

            RuleFor(r => r.MERCHANT_CITY)
                .NotEmpty()
                .WithMessage("City required.");

            RuleFor(r => r.MERCHANT_CITY)
                .Length(0, 20)
                .WithMessage("You max enter 20 character for city.");

            RuleFor(r => r.MERCHANT_PHONE)
                .NotEmpty()
                .WithMessage("Merchant phone required.");

            RuleFor(r => r.MERCHANT_PHONE)
                .Length(0, 10)
                .WithMessage("You max enter 10 character for merchant phone.");

            RuleFor(r => r.POST_CODE)
                .Length(0, 10)
                .WithMessage("You max enter 10 characters for post code.");

            RuleFor(r => r.MCG)
                .NotNull()
                .WithMessage("MCG required.");

            RuleFor(r => r.MCC)
                .NotNull()
                .WithMessage("MCC required.");

            RuleFor(r => r.MCC)
                .Length(0, 4)
                .WithMessage("You max enter 4 character for MCC.");

            RuleFor(r => r.TCC)
                .NotNull()
                .WithMessage("TXN Category required.");

            RuleFor(r => r.TCC)
                .Length(0, 2)
                .WithMessage("You max enter 2 character for TXN Category.");

            RuleFor(r => r.TCC)
                .Matches("^[0-9a-fA-F]*$")
                .WithMessage("TCC value must be binary.");

            RuleFor(r => r.TERMINAL_SUPPORT_PHONE)
                .NotNull()
                .WithMessage("Support Phone required.");

            RuleFor(r => r.TERMINAL_SUPPORT_PHONE)
                .Length(0, 10)
                .WithMessage("You max enter 10 character for support phone.");

            RuleFor(r => r.TERMINAL_AUTORISATION_PHONE)
                .NotNull()
                .WithMessage("Autorisation Phone required.");

            RuleFor(r => r.TERMINAL_AUTORISATION_PHONE)
                .Length(0, 10)
                .WithMessage("You max enter 10 character for autorisation phone.");

            RuleFor(r => r.SOCIAL_SECURITY_NUMBER)
                .NotNull()
                .WithMessage("ID No required.");

            RuleFor(r => r.SOCIAL_SECURITY_NUMBER)
                .Length(0, 11)
                .WithMessage("You max enter 11 character for ID No");

            RuleFor(r => r.TAXNUMBER)
                .NotNull()
                .WithMessage("Tax number required.");

            RuleFor(r => r.TAXNUMBER)
                .Length(0, 10)
                .WithMessage("You max enter 10 character for tax number.");

            RuleFor(r => r.TAXOFFICE)
                .NotNull()
                .WithMessage("Tax office required.");

            RuleFor(r => r.TAXOFFICE)
                .Length(0, 20)
                .WithMessage("You max enter 20 character for tax office.");

            RuleFor(r => r.DEFAULT_CURRENCY)
                .NotNull()
                .WithMessage("Currency required.");

            RuleFor(r => r.DEFAULT_CURRENCY)
                .Length(0, 3)
                .WithMessage("You max enter 3 character for currency.");

            RuleFor(r => r.STATUS)
                .NotNull()
                .WithMessage("Status required.");
        }
    }
}