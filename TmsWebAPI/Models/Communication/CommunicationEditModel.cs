using FluentValidation.Attributes;
using System.ComponentModel;
using Verisoft.Applications.BackOffice.Validator.Communication;

namespace Verisoft.Applications.BackOffice.Models.Communication
{
    [Validator(typeof(CommunicationEditModelValidator))]
    public class CommunicationEditModel : BaseModel
    {
        public int COMMUNICATION_ID { get; set; }

        [DisplayName("Name")]
        public string NAME { get; set; }

        [DisplayName("Auth. Host IP-1")]
        public string ETHERNET_AUTH_HOST_IP1 { get; set; }

        [DisplayName("Port")]
        public int? ETHERNET_AUTH_HOST_PORT1 { get; set; }

        [DisplayName("Auth. Host IP-2")]
        public string ETHERNET_AUTH_HOST_IP2 { get; set; }

        [DisplayName("Port")]
        public int? ETHERNET_AUTH_HOST_PORT2 { get; set; }

        [DisplayName("Auth. Host IP-3")]
        public string ETHERNET_AUTH_HOST_IP3 { get; set; }

        [DisplayName("Port")]
        public int? ETHERNET_AUTH_HOST_PORT3 { get; set; }

        [DisplayName("Param. Host IP-1")]
        public string ETHERNET_PARAM_HOST_IP1 { get; set; }

        [DisplayName("Port")]
        public int? ETHERNET_PARAM_HOST_PORT1 { get; set; }

        [DisplayName("Param. Host IP-2")]
        public string ETHERNET_PARAM_HOST_IP2 { get; set; }

        [DisplayName("Port")]
        public int? ETHERNET_PARAM_HOST_PORT2 { get; set; }

        [DisplayName("Param. Host IP-3")]
        public string ETHERNET_PARAM_HOST_IP3 { get; set; }

        [DisplayName("Port")]
        public int? ETHERNET_PARAM_HOST_PORT3 { get; set; }

        [DisplayName("APN")]
        public string GPRS_APN { get; set; }

        [DisplayName("Login Name")]
        public string GPRS_LOGIN_NAME { get; set; }

        [DisplayName("Password")]
        public string GPRS_LOGIN_PASS { get; set; }

        [DisplayName("Auth. Host IP-1")]
        public string GPRS_AUTH_HOST_IP1 { get; set; }

        [DisplayName("Port")]
        public int? GPRS_AUTH_HOST_PORT1 { get; set; }

        [DisplayName("Auth. Host Ip-2")]
        public string GPRS_AUTH_HOST_IP2 { get; set; }

        [DisplayName("Port")]
        public int? GPRS_AUTH_HOST_PORT2 { get; set; }

        [DisplayName("Auth. Host IP-3")]
        public string GPRS_AUTH_HOST_IP3 { get; set; }

        [DisplayName("Port")]
        public int? GPRS_AUTH_HOST_PORT3 { get; set; }

        [DisplayName("Param. Host IP-1")]
        public string GPRS_PARAM_HOST_IP1 { get; set; }

        [DisplayName("Port")]
        public int? GPRS_PARAM_HOST_PORT1 { get; set; }

        [DisplayName("Param. Host IP-2")]
        public string GPRS_PARAM_HOST_IP2 { get; set; }

        [DisplayName("Port")]
        public int? GPRS_PARAM_HOST_PORT2 { get; set; }

        [DisplayName("Param. Host IP-3")]
        public string GPRS_PARAM_HOST_IP3 { get; set; }

        [DisplayName("Port")]
        public int? GPRS_PARAM_HOST_PORT3 { get; set; }
    }
}