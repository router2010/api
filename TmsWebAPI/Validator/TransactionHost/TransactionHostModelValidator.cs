using FluentValidation;
using TmsWebAPI.Models.TransactionHost;

namespace TmsWebAPI.Validator.TransactionHost
{
    public class TransactionHostModelValidator : AbstractValidator<TransactionHostModel>
    {
        public TransactionHostModelValidator()
        {
            RuleFor(r => r.PARAM_IP).NotNull().WithMessage("{PropertyName} required.");

            RuleFor(r => r.PARAM_PORT)
                .Length(0, 100)
                .WithMessage("You max enter {MaxLength} character for {PropertyName}.");

            RuleFor(r => r.FIRST_TRANSACTION_IP)
                .NotNull()
                .WithMessage("{PropertyName} required.");

            RuleFor(r => r.FIRST_TRANSACTION_PORT)
                .NotNull()
                .WithMessage("{PropertyName} required.");

            RuleFor(r => r.SECOND_TRANSACTION_IP)
                .NotNull()
                .WithMessage("{PropertyName} required.");

            RuleFor(r => r.SECOND_TRANSACTION_PORT)
                .NotNull()
                .WithMessage("{PropertyName} required.");
        }
    }
}
