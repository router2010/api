using System;
using FluentValidation;
using Verisoft.Applications.BackOffice.Models.Acquirer;
using Verisoft.Modules.Services;

namespace Verisoft.Applications.BackOffice.Validator.Acquirer
{
    public class AcquirerEditModelValidator : AbstractValidator<AcquirerEditModel>
    {
        public AcquirerEditModelValidator()
        {
            //var acquirerRepository = DependencyResolver.Current.GetService<IAcquirerRepository>();

            RuleFor(r => r.NAME)
                .NotNull()
                .WithMessage("Name required.");

            RuleFor(r => r.NAME)
                .Length(0, 50)
                .WithMessage("You max enter 50 character for name.");

            //RuleFor(c => c.NAME)
            //    .Must((model, name) => IsValidUniqueAcqurierName(model, acquirerRepository))
            //    .WithMessage("This name already exists.");

            RuleFor(r => r.DISPLAY_NAME)
                .NotNull()
                .WithMessage("Display Name required.");

            RuleFor(r => r.DISPLAY_NAME)
                .Length(0, 16)
                .WithMessage("You max enter 16 character for display name.");

            RuleFor(r => r.SHORT_NAME)
                .NotNull()
                .WithMessage("Short Name required.");

            RuleFor(r => r.SHORT_NAME)
                .Length(0, 16)
                .WithMessage("You max enter 16 character for short name.");

            RuleFor(r => r.ACQUIRER_CODE)
                .NotNull()
                .WithMessage("Code required.");

            RuleFor(r => r.ACQUIRER_CODE)
                .Length(0, 4)
                .WithMessage("You max enter 4 character for code.");

            RuleFor(c => c.ACQUIRER_CODE)
                .Matches("^[0-9]+$")
                .WithMessage("This code must be numeric.");

            //RuleFor(c => c.ACQUIRER_CODE)
            //    .Must((model, accquirerCode) => IsValidUniqueAcquirerCode(model, acquirerRepository))
            //    .WithMessage("This code already exists.");

            RuleFor(r => r.STATUS)
                .NotNull()
                .WithMessage("Status required.");
        }

        private bool IsValidUniqueAcqurierName(AcquirerEditModel model, IAcquirerRepository acquirerRepository)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (acquirerRepository == null)
                throw new ArgumentNullException(nameof(acquirerRepository));

            var acquirer = acquirerRepository.FindFirstBy(r => r.Name == model.NAME && r.AcquirerId != model.ACQUIRER_ID);
            if (acquirer == null)
                return true;

            return false;
        }

        private bool IsValidUniqueAcquirerCode(AcquirerEditModel model, IAcquirerRepository acquirerRepository)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (acquirerRepository == null)
                throw new ArgumentNullException(nameof(acquirerRepository));

            var acquirer = acquirerRepository.FindFirstBy(r => r.AcquirerCode == model.ACQUIRER_CODE && r.AcquirerId != model.ACQUIRER_ID);
            if (acquirer == null)
                return true;

            return false;
        }
    }
}