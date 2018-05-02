using System;
using FluentValidation;
using Verisoft.Applications.BackOffice.Models.Merchant;
using Verisoft.Modules.Services.Merchant;

namespace Verisoft.Applications.BackOffice.Validator.Merchant
{
    public class MerchantEditModelValidator : AbstractValidator<MerchantEditModel>
    {
        public MerchantEditModelValidator()
        {
            //var merchantRepository = DependencyResolver.Current.GetService<IMerchantRepository>();

            RuleFor(r => r.MERCHANT_CODE)
                .NotNull()
                .WithMessage("Merchant ID required.");

            RuleFor(r => r.MERCHANT_CODE)
                .Length(0, 15)
                .WithMessage("You max enter 15 character for merchant ID.");

            //RuleFor(c => c.MERCHANT_CODE)
            //    .Must((model, merchantCode) => IsValidUniqueMerchantCode(model, merchantRepository))
            //    .WithMessage("This merchant ID already exists.");

            RuleFor(r => r.NAME)
                .NotNull()
                .WithMessage("Name required.");

            RuleFor(r => r.NAME)
                .Length(0, 40)
                .WithMessage("You max enter 40 character for name.");

            RuleFor(r => r.DBA)
                .NotNull()
                .WithMessage("DBA required.");

            RuleFor(r => r.DBA)
                .Length(0, 40)
                .WithMessage("You max enter 40 character for DBA.");

            RuleFor(r => r.MCG)
                .NotNull()
                .WithMessage("MCG required.");

            RuleFor(r => r.MCC)
                .NotNull()
                .WithMessage("MCC required.");

            RuleFor(r => r.MCC)
                .Length(0, 4)
                .WithMessage("You max enter 4 character for MCC.");

            RuleFor(r => r.SLOGAN)
                .Length(0, 400)
                .WithMessage("You max enter 400 character for slogan.");

            RuleFor(r => r.MESSAGE)
                .Length(0, 1000)
                .WithMessage("You max enter 1000 character for message.");

            RuleFor(r => r.OTHER_MESSAGE)
                .Length(0, 1000)
                .WithMessage("You max enter 1000 character for other message.");

            RuleFor(r => r.PAYMENT_DELAY_TYPE_ID)
                .NotNull()
                .WithMessage("Payment Delay required.");

            RuleFor(r => r.ACCOUNT_NUMBER)
                .Length(0, 1000)
                .WithMessage("You max enter 50 character for A/C #.");

            RuleFor(r => r.STATUS)
                .NotNull()
                .WithMessage("Status required.");
        }

        private bool IsValidUniqueMerchantCode(MerchantEditModel model, IMerchantRepository merchantRepository)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (merchantRepository == null)
                throw new ArgumentNullException(nameof(merchantRepository));

            var merchant = merchantRepository.FindFirstBy(r => r.MerchantCode == model.MERCHANT_CODE && r.MerchantId != model.MERCHANT_ID);
            if (merchant == null)
                return true;

            return false;
        }
    }
}