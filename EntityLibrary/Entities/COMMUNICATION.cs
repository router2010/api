using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class COMMUNICATION
    {
        public COMMUNICATION()
        {
            this.TERMINAL = new HashSet<TERMINAL>();
        }
        
        [Key]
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
        public DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }
        public int STATUS { get; set; }

        public virtual USER USER { get; set; }
        public virtual USER USER1 { get; set; }
        public virtual CONSTANT CONSTANT { get; set; }
        public virtual ICollection<TERMINAL> TERMINAL { get; set; }
    }
}
