using System;
using FluentValidation;
using Verisoft.Applications.BackOffice.Models.Communication;
using Verisoft.Modules.Services.Communication;

namespace Verisoft.Applications.BackOffice.Validator.Communication
{
    public class CommunicationEditModelValidator : AbstractValidator<CommunicationEditModel>
    {
        public CommunicationEditModelValidator()
        {
          //  var communicationRepository = DependencyResolver.Current.GetService<ICommunicationRepository>();

            RuleFor(r => r.NAME)
                .NotNull()
                .WithMessage("Name required.");

            RuleFor(r => r.NAME)
                .Length(0, 50)
                .WithMessage("You max enter 50 character for name.");

            //RuleFor(c => c.NAME)
            //    .Must((model, name) => IsValidUniqueBinName(model, communicationRepository))
            //    .WithMessage("This name already exists.");

            RuleFor(r => r.ETHERNET_AUTH_HOST_IP1)
                .NotNull()
                .WithMessage("Ethernet Auth. Host IP-1 required.");

            RuleFor(r => r.ETHERNET_AUTH_HOST_IP1)
                .Length(0, 15)
                .WithMessage("You max enter 15 character for Ethernet Auth. Host IP-1.");

            RuleFor(r => r.ETHERNET_AUTH_HOST_PORT1)
                .NotNull()
                .WithMessage("Ethernet Auth. Host Port-1 required.");

            RuleFor(r => r.ETHERNET_AUTH_HOST_IP2)
                .NotNull()
                .WithMessage("Ethernet Auth. Host IP-2 required.");

            RuleFor(r => r.ETHERNET_AUTH_HOST_IP2)
                .Length(0, 15)
                .WithMessage("You max enter 15 character for Ethernet Auth. Host IP-2.");

            RuleFor(r => r.ETHERNET_AUTH_HOST_PORT2)
                .NotNull()
                .WithMessage("Ethernet Auth. Host Port-2 required.");

            RuleFor(r => r.ETHERNET_AUTH_HOST_IP3)
                .NotNull()
                .WithMessage("Ethernet Auth. Host IP-3 required.");

            RuleFor(r => r.ETHERNET_AUTH_HOST_IP3)
                .Length(0, 15)
                .WithMessage("You max enter 15 character for Ethernet Auth. Host IP-3.");

            RuleFor(r => r.ETHERNET_AUTH_HOST_PORT3)
                .NotNull()
                .WithMessage("Ethernet Auth. Host Port-3 required.");

            RuleFor(r => r.ETHERNET_PARAM_HOST_IP1)
                .NotNull()
                .WithMessage("Ethernet Param. Host IP-1 required.");

            RuleFor(r => r.ETHERNET_PARAM_HOST_IP1)
                .Length(0, 15)
                .WithMessage("You max enter 15 character for Ethernet Param. Host IP-1.");

            RuleFor(r => r.ETHERNET_PARAM_HOST_PORT1)
                .NotNull()
                .WithMessage("Ethernet Param. Host Port-1 required.");

            RuleFor(r => r.ETHERNET_PARAM_HOST_IP2)
                .NotNull()
                .WithMessage("Ethernet Param. Host IP-2 required.");

            RuleFor(r => r.ETHERNET_PARAM_HOST_IP2)
                .Length(0, 15)
                .WithMessage("You max enter 15 character for Ethernet Param. Host IP-2.");

            RuleFor(r => r.ETHERNET_PARAM_HOST_PORT2)
                .NotNull()
                .WithMessage("Ethernet Param. Host Port-2 required.");

            RuleFor(r => r.ETHERNET_PARAM_HOST_IP3)
                .NotNull()
                .WithMessage("Ethernet Param. Host IP-3 required.");

            RuleFor(r => r.ETHERNET_PARAM_HOST_IP3)
                .Length(0, 15)
                .WithMessage("You max enter 15 character for Ethernet Param. Host IP-3.");

            RuleFor(r => r.ETHERNET_PARAM_HOST_PORT3)
                .NotNull()
                .WithMessage("Ethernet Param. Host Port-3 required.");

            RuleFor(r => r.GPRS_APN)
                .NotNull()
                .WithMessage("GPRS APN required.");

            RuleFor(r => r.GPRS_APN)
                .Length(0, 16)
                .WithMessage("You max enter 16 character for GPRS APN.");

            RuleFor(r => r.GPRS_LOGIN_NAME)
                .NotNull()
                .WithMessage("GPRS Login Name required.");

            RuleFor(r => r.GPRS_LOGIN_NAME)
                .Length(0, 33)
                .WithMessage("You max enter 33 character for GPRS Login Name.");

            RuleFor(r => r.GPRS_LOGIN_PASS)
                .NotNull()
                .WithMessage("GPRS Login Password required.");

            RuleFor(r => r.GPRS_LOGIN_PASS)
                .Length(0, 33)
                .WithMessage("You max enter 33 character for GPRS Login Password.");

            RuleFor(r => r.GPRS_AUTH_HOST_IP1)
                .NotNull()
                .WithMessage("GPRS Auth. Host IP-1 required.");

            RuleFor(r => r.GPRS_AUTH_HOST_IP1)
                .Length(0, 15)
                .WithMessage("You max enter 15 character for GPRS Auth. Host IP-1.");

            RuleFor(r => r.GPRS_AUTH_HOST_PORT1)
                .NotNull()
                .WithMessage("GPRS Auth. Host Port-1 required.");

            RuleFor(r => r.GPRS_AUTH_HOST_IP2)
                .NotNull()
                .WithMessage("GPRS Auth. Host IP-2 required.");

            RuleFor(r => r.GPRS_AUTH_HOST_IP2)
                .Length(0, 15)
                .WithMessage("You max enter 15 character for GPRS Auth. Host IP-2.");

            RuleFor(r => r.GPRS_AUTH_HOST_PORT2)
                .NotNull()
                .WithMessage("GPRS Auth. Host Port-2 required.");

            RuleFor(r => r.GPRS_AUTH_HOST_IP3)
                .NotNull()
                .WithMessage("GPRS Auth. Host IP-3 required.");

            RuleFor(r => r.GPRS_AUTH_HOST_IP3)
                .Length(0, 15)
                .WithMessage("You max enter 15 character for GPRS Auth. Host IP-3.");

            RuleFor(r => r.GPRS_AUTH_HOST_PORT3)
                .NotNull()
                .WithMessage("GPRS Auth. Host Port-3 required.");

            RuleFor(r => r.GPRS_PARAM_HOST_IP1)
                .NotNull()
                .WithMessage("GPRS Param. Host IP-1 required.");

            RuleFor(r => r.GPRS_PARAM_HOST_IP1)
                .Length(0, 15)
                .WithMessage("You max enter 15 character for GPRS Param. Host IP-1.");

            RuleFor(r => r.GPRS_PARAM_HOST_PORT1)
                .NotNull()
                .WithMessage("GPRS Param. Host Port-1 required.");

            RuleFor(r => r.GPRS_PARAM_HOST_IP2)
                .NotNull()
                .WithMessage("GPRS Param. Host IP-2 required.");

            RuleFor(r => r.GPRS_PARAM_HOST_IP2)
                .Length(0, 15)
                .WithMessage("You max enter 15 character for GPRS Param. Host IP-2.");

            RuleFor(r => r.GPRS_PARAM_HOST_PORT2)
                .NotNull()
                .WithMessage("GPRS Param. Host Port-2 required.");

            RuleFor(r => r.GPRS_PARAM_HOST_IP3)
                .NotNull()
                .WithMessage("GPRS Param. Host IP-3 required.");

            RuleFor(r => r.GPRS_PARAM_HOST_IP3)
                .Length(0, 15)
                .WithMessage("You max enter 15 character for GPRS Param. Host IP-3.");

            RuleFor(r => r.GPRS_PARAM_HOST_PORT3)
                .NotNull()
                .WithMessage("GPRS Param. Host Port-3 required.");

            RuleFor(r => r.STATUS)
                .NotNull()
                .WithMessage("Status required.");
        }

        private bool IsValidUniqueBinName(CommunicationEditModel model, ICommunicationRepository communicationRepository)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (communicationRepository == null)
                throw new ArgumentNullException(nameof(communicationRepository));

            var bin = communicationRepository.FindFirstBy(r => r.Name == model.NAME && r.CommunicationId != model.COMMUNICATION_ID);
            if (bin == null)
                return true;

            return false;
        }
    }
}