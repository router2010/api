using System;
using FluentValidation;
using TmsWebAPI.Models.Issuer;
using Verisoft.Modules.Services.Issuer;

namespace Verisoft.Applications.BackOffice.Validator.Issuer
{
    public class IssuerEditModelValidator : AbstractValidator<IssuerEditModel>
    {
        public IssuerEditModelValidator()
        {
            //var issuerRepository = DependencyResolver.Current.GetService<IIssuerRepository>();

            RuleFor(r => r.NAME)
                .NotNull()
                .WithMessage("Name required.");

            RuleFor(r => r.NAME)
                .Length(0, 50)
                .WithMessage("You max enter 50 character for name.");

            //RuleFor(c => c.NAME)
            //    .Must((model, name) => IsValidUniqueIssuerName(model, issuerRepository))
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

            RuleFor(r => r.ISSUER_CODE)
                .NotNull()
                .WithMessage("Code required.");

            RuleFor(r => r.ISSUER_CODE)
                .Length(0, 4)
                .WithMessage("You max enter 4 character for code.");

            RuleFor(c => c.ISSUER_CODE)
                .Matches("^[0-9]+$")
                .WithMessage("This code must be numeric.");

            //RuleFor(c => c.ISSUER_CODE)
            //    .Must((model, issuerCode) => IsValidUniqueIssuerCode(model, issuerRepository))
            //    .WithMessage("This code already exists.");

            RuleFor(r => r.STATUS)
                .NotNull()
                .WithMessage("Status required.");
        }

        private bool IsValidUniqueIssuerName(IssuerEditModel model, IIssuerRepository issuerRepository)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (issuerRepository == null)
                throw new ArgumentNullException(nameof(issuerRepository));

            var issuer = issuerRepository.FindFirstBy(r => r.Name == model.NAME && r.IssuerId != model.ISSUER_ID);
            if (issuer == null)
                return true;

            return false;
        }

        private bool IsValidUniqueIssuerCode(IssuerEditModel model, IIssuerRepository issuerRepository)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (issuerRepository == null)
                throw new ArgumentNullException(nameof(issuerRepository));

            var issuer = issuerRepository.FindFirstBy(r => r.IssuerCode == model.ISSUER_CODE && r.IssuerId != model.ISSUER_ID);
            if (issuer == null)
                return true;

            return false;
        }
    }
}