using System;
using FluentValidation;
using Verisoft.Applications.BackOffice.Models.Terminal;
using Verisoft.Modules.Services.Terminal;

namespace Verisoft.Applications.BackOffice.Validator.Terminal
{
    public class TerminalEditModelValidator : AbstractValidator<TerminalEditModel>
    {
        public TerminalEditModelValidator()
        {
            //var terminalRepository = DependencyResolver.Current.GetService<ITerminalRepository>();

            RuleFor(r => r.TERMINAL_CODE)
                .NotNull()
                .WithMessage("Terminal ID required.");

            RuleFor(r => r.TERMINAL_CODE)
                .Length(0, 8)
                .WithMessage("You max enter 8 character for terminal ID.");

            //RuleFor(c => c.TERMINAL_CODE)
            //    .Must((model, terminalCode) => IsValidUniqueTerminalCode(model, terminalRepository))
            //    .WithMessage("This terminal ID already exists.");

            RuleFor(r => r.MERCHANT_ID)
                .NotNull()
                .WithMessage("Merchant required.");

            RuleFor(r => r.COMMUNICATION_ID)
                .NotNull()
                .WithMessage("Communication required.");

            RuleFor(r => r.MCG)
                .NotNull()
                .WithMessage("MCG required.");

            RuleFor(r => r.MCC)
                .NotNull()
                .WithMessage("MCC required.");

            RuleFor(r => r.MCC)
                .Length(0, 4)
                .WithMessage("You max enter 4 character for MCC.");

            RuleFor(r => r.STORE_NO)
                .Length(0, 20)
                .WithMessage("You max enter 20 character for store no.");

            RuleFor(r => r.ECR_NO)
                .Length(0, 20)
                .WithMessage("You max enter 20 character for ECR no.");

            RuleFor(r => r.SLIP_NAME)
                .Length(0, 40)
                .WithMessage("You max enter 40 character for slip name.");

            RuleFor(r => r.SLOGAN)
                .Length(0, 40)
                .WithMessage("You max enter 40 character for slogan.");

            RuleFor(r => r.LOGO)
                .Length(0, 40)
                .WithMessage("You max enter 40 character for logo.");

            RuleFor(r => r.MESSAGE)
                .Length(0, 1000)
                .WithMessage("You max enter 40 character for message.");

            RuleFor(r => r.MODEL_ID)
                .NotNull()
                .WithMessage("Terminal model required.");

            RuleFor(r => r.SERIAL_NO)
                .NotNull()
                .WithMessage("S/N required.");

            RuleFor(r => r.SERIAL_NO)
                .Length(0, 50)
                .WithMessage("You max enter 50 character for S/N.");

            //RuleFor(r => r.KSN)
            //    .Length(0, 50)
            //    .WithMessage("You max enter 50 character for KSN.");

            //RuleFor(r => r.TPK)
            //    .Length(0, 50)
            //    .WithMessage("You max enter 50 character for TPK.");

            RuleFor(r => r.BAT)
                .Length(0, 5)
                .WithMessage("You max enter 5 character for BAT.");

            RuleFor(r => r.SEQ)
                .Length(0, 5)
                .WithMessage("You max enter 5 character for SEQ.");

            RuleFor(r => r.ADMIN_PASSWORD)
                .Length(0, 10)
                .WithMessage("You max enter 10 character for admin.");

            RuleFor(r => r.PASSWORD_1)
                .Length(0, 10)
                .WithMessage("You max enter 10 character for pass 1.");

            RuleFor(r => r.PASSWORD_2)
                .Length(0, 10)
                .WithMessage("You max enter 10 character for pass 2.");

            RuleFor(r => r.PASSWORD_3)
                .Length(0, 10)
                .WithMessage("You max enter 10 character for pass 3.");

            //RuleFor(r => r.PAYMENT_DELAY_TYPE_ID)
            //    .NotNull()
            //    .WithMessage("Payment delay required.");

            //RuleFor(r => r.ACCOUNT_NUMBER)
            //    .Length(0, 50)
            //    .WithMessage("You max enter 50 character for A/C #.");

            RuleFor(r => r.MAX_TRANSACTION_COUNT_IN_BATCH)
                .NotNull()
                .WithMessage("Max. Transaction Count in Batch required.");

            RuleFor(r => r.AUTOMATIC_EOD)
                .NotNull()
                .WithMessage("Automatic End Of Day required.");

            //RuleFor(r => r.AUTOMATIC_EOD_TIME)
            //    .NotNull()
            //    .WithMessage("Automatic End Of Day Time required.");

            RuleFor(c => c.AUTOMATIC_EOD_TIME)
                .Must((model, AUTOMATIC_EOD_TIME) => CheckAutomaticEODTime(model))
                .WithMessage("Automatic End Of Day Time required.");

            RuleFor(r => r.AUTO_EOD_MAX_HANDSHALE_TRY_COUNT)
                .NotNull()
                .WithMessage("Automatic End Of Day Handshale Try Count required.");

            RuleFor(r => r.AUTO_EOD_MAX_HANDSHALE_PERIOD)
                .NotNull()
                .WithMessage("Automatic End Of Day Handshale Period required.");

            RuleFor(r => r.WAITING_TIME_AFTER_MANUAL_EOD)
                .NotNull()
                .WithMessage("Waiting Time After Manual End of Day required.");

            RuleFor(r => r.TMK_ID_PREFIX)
                .Length(0, 6)
                .WithMessage("You max enter 6 character for TMK ID prefix.");

            RuleFor(r => r.TMK_ID_SEQ)
                .Length(0, 8)
                .WithMessage("You max enter 8 character for TMK ID Seq.");

            RuleFor(c => c.TMK_ID_SEQ)
                .Matches("^[0-9]+$")
                .WithMessage("TMK ID Seq must be numeric.");

            RuleFor(r => r.STATUS)
                .NotNull()
                .WithMessage("Status required.");

            RuleFor(r => r.CONTACTINFO.ADDRESS)
                .NotNull()
                .WithMessage("Street Address required.");

            RuleFor(r => r.CONTACTINFO.STATE)
                .NotNull()
                .WithMessage("Town required.");

            RuleFor(r => r.CONTACTINFO.CITY)
                .NotNull()
                .WithMessage("City required.");

            RuleFor(r => r.CONTACTINFO.PHONE)
                .NotNull()
                .WithMessage("Phone required.");
        }

        private bool CheckAutomaticEODTime(TerminalEditModel model)
        {
            if (model.AUTOMATIC_EOD && !model.AUTOMATIC_EOD_TIME.HasValue)
                return false;

            return true;
        }

        private bool IsValidUniqueTerminalCode(TerminalEditModel model, ITerminalRepository terminalRepository)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (terminalRepository == null)
                throw new ArgumentNullException(nameof(terminalRepository));

            var terminal = terminalRepository.FindFirstBy(r => r.TerminalCode == model.TERMINAL_CODE && r.TerminalId != model.TERMINAL_ID);
            if (terminal == null)
                return true;

            return false;
        }
    }
}