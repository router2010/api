using System;
using FluentValidation;
using Verisoft.Applications.BackOffice.Models.Bins;
using Verisoft.Modules.Services.BIN_;

namespace Verisoft.Applications.BackOffice.Validator.Bins
{
    public class BinEditModelValidator : AbstractValidator<BinEditModel>
    {
        public BinEditModelValidator()
        {
            //var binRepository = DependencyResolver.Current.GetService<IBinRepository>();

            RuleFor(r => r.ISSUER_ID)
                .NotNull()
                .WithMessage("Issuer required.");

            RuleFor(r => r.ACQUIRER_ID)
                .NotNull()
                .WithMessage("Acquirer required.");

            RuleFor(r => r.BRAND_ID)
                .NotNull()
                .WithMessage("Brand required.");

            RuleFor(r => r.SHARED_BRAND_ID)
                .NotNull()
                .WithMessage("Shared Brand required.");

            RuleFor(r => r.CARD_TYPE_ID)
                .NotNull()
                .WithMessage("Product Type required.");

            RuleFor(r => r.NAME)
                .NotNull()
                .WithMessage("Name required.");

            RuleFor(r => r.NAME)
                .Length(0, 50)
                .WithMessage("You max enter 50 character for name.");

            //RuleFor(c => c.NAME)
            //    .Must((model, name) => IsValidUniqueBinName(model, binRepository))
            //    .WithMessage("This name already exists.");

            RuleFor(r => r.BIN_NUMBER)
                .NotNull()
                .WithMessage("BIN required.");

            RuleFor(r => r.BIN_NUMBER)
                .Length(0, 6)
                .WithMessage("You max enter 6 character for BIN.");

            //RuleFor(c => c.BIN_NUMBER)
            //    .Must((model, binNumber) => IsValidUniqueBinNumber(model, binRepository))
            //    .WithMessage("This BIN already exists.");

            RuleFor(c => c.BIN_NUMBER)
                .Matches("^[0-9]+$")
                .WithMessage("BIN must be numeric.");

            RuleFor(r => r.STATUS)
                .NotNull()
                .WithMessage("Status required.");
        }

        private bool IsValidUniqueBinName(BinEditModel model, IBinRepository binRepository)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (binRepository == null)
                throw new ArgumentNullException(nameof(binRepository));

            var bin = binRepository.FindFirstBy(r => r.Name == model.NAME && r.BinId != model.BIN_ID);
            if (bin == null)
                return true;

            return false;
        }

        private bool IsValidUniqueBinNumber(BinEditModel model, IBinRepository binRepository)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (binRepository == null)
                throw new ArgumentNullException(nameof(binRepository));

            var bin = binRepository.FindFirstBy(r => r.BinNumber == model.BIN_NUMBER && r.BinId != model.BIN_ID);
            if (bin == null)
                return true;

            return false;
        }
    }
}