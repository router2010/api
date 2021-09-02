using FluentValidation.Attributes;
using Verisoft.Applications.BackOffice.Validator.Communication;

namespace Verisoft.Applications.BackOffice.Models.Communication
{
    [Validator(typeof(CommunicationEditModelValidator))]
    public class CommunicationEditModel : BaseModel
    {
        public int COMMUNICATION_ID { get; set; }

        public string NAME { get; set; }

        public string ETHERNET_AUTH_HOST_IP1 { get; set; }

        public int? ETHERNET_AUTH_HOST_PORT1 { get; set; }

        public string ETHERNET_AUTH_HOST_IP2 { get; set; }

        public int? ETHERNET_AUTH_HOST_PORT2 { get; set; }

        public string ETHERNET_AUTH_HOST_IP3 { get; set; }

        public int? ETHERNET_AUTH_HOST_PORT3 { get; set; }

        public string ETHERNET_PARAM_HOST_IP1 { get; set; }

        public int? ETHERNET_PARAM_HOST_PORT1 { get; set; }

        public string ETHERNET_PARAM_HOST_IP2 { get; set; }

        public int? ETHERNET_PARAM_HOST_PORT2 { get; set; }

        public string ETHERNET_PARAM_HOST_IP3 { get; set; }

        public int? ETHERNET_PARAM_HOST_PORT3 { get; set; }

        public string GPRS_APN { get; set; }

        public string GPRS_LOGIN_NAME { get; set; }

        public string GPRS_LOGIN_PASS { get; set; }

        public string GPRS_AUTH_HOST_IP1 { get; set; }

        public int? GPRS_AUTH_HOST_PORT1 { get; set; }

        public string GPRS_AUTH_HOST_IP2 { get; set; }

        public int? GPRS_AUTH_HOST_PORT2 { get; set; }

        public string GPRS_AUTH_HOST_IP3 { get; set; }

        public int? GPRS_AUTH_HOST_PORT3 { get; set; }

        public string GPRS_PARAM_HOST_IP1 { get; set; }

        public int? GPRS_PARAM_HOST_PORT1 { get; set; }

        public string GPRS_PARAM_HOST_IP2 { get; set; }

        public int? GPRS_PARAM_HOST_PORT2 { get; set; }

        public string GPRS_PARAM_HOST_IP3 { get; set; }

        public int? GPRS_PARAM_HOST_PORT3 { get; set; }
    }
}