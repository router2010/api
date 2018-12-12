using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Communication
    {
        public Communication()
        {
            Terminal = new HashSet<Terminal>();
        }

        public int CommunicationId { get; set; }
        public string Name { get; set; }
        public string EthernetAuthHostIp1 { get; set; }
        public int? EthernetAuthHostPort1 { get; set; }
        public string EthernetAuthHostIp2 { get; set; }
        public int? EthernetAuthHostPort2 { get; set; }
        public string EthernetAuthHostIp3 { get; set; }
        public int? EthernetAuthHostPort3 { get; set; }
        public string EthernetParamHostIp1 { get; set; }
        public int? EthernetParamHostPort1 { get; set; }
        public string EthernetParamHostIp2 { get; set; }
        public int? EthernetParamHostPort2 { get; set; }
        public string EthernetParamHostIp3 { get; set; }
        public int? EthernetParamHostPort3 { get; set; }
        public string GprsApn { get; set; }
        public string GprsLoginName { get; set; }
        public string GprsLoginPass { get; set; }
        public string GprsAuthHostIp1 { get; set; }
        public int? GprsAuthHostPort1 { get; set; }
        public string GprsAuthHostIp2 { get; set; }
        public int? GprsAuthHostPort2 { get; set; }
        public string GprsAuthHostIp3 { get; set; }
        public int? GprsAuthHostPort3 { get; set; }
        public string GprsParamHostIp1 { get; set; }
        public int? GprsParamHostPort1 { get; set; }
        public string GprsParamHostIp2 { get; set; }
        public int? GprsParamHostPort2 { get; set; }
        public string GprsParamHostIp3 { get; set; }
        public int? GprsParamHostPort3 { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual Constant StatusNavigation { get; set; }
        public virtual ICollection<Terminal> Terminal { get; set; }
    }
}
