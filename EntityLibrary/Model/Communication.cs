using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Communication
    {
        public Communication()
        {
            Terminal = new HashSet<Terminal>();
        }

        [Key]
        public int CommunicationId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(15)]
        public string EthernetAuthHostIp1 { get; set; }
        public int? EthernetAuthHostPort1 { get; set; }

        [StringLength(15)]
        public string EthernetAuthHostIp2 { get; set; }
        public int? EthernetAuthHostPort2 { get; set; }

        [StringLength(15)]
        public string EthernetAuthHostIp3 { get; set; }
        public int? EthernetAuthHostPort3 { get; set; }

        [StringLength(15)]
        public string EthernetParamHostIp1 { get; set; }
        public int? EthernetParamHostPort1 { get; set; }

        [StringLength(15)]
        public string EthernetParamHostIp2 { get; set; }
        public int? EthernetParamHostPort2 { get; set; }

        [StringLength(15)]
        public string EthernetParamHostIp3 { get; set; }
        public int? EthernetParamHostPort3 { get; set; }

        [StringLength(16)]
        public string GprsApn { get; set; }

        [StringLength(33)]
        public string GprsLoginName { get; set; }

        [StringLength(33)]
        public string GprsLoginPass { get; set; }

        [StringLength(15)]
        public string GprsAuthHostIp1 { get; set; }
      
        public int? GprsAuthHostPort1 { get; set; }

        [StringLength(15)]
        public string GprsAuthHostIp2 { get; set; }
        public int? GprsAuthHostPort2 { get; set; }

        [StringLength(15)]
        public string GprsAuthHostIp3 { get; set; }
        public int? GprsAuthHostPort3 { get; set; }

        [StringLength(15)]
        public string GprsParamHostIp1 { get; set; }
        public int? GprsParamHostPort1 { get; set; }

        [StringLength(15)]
        public string GprsParamHostIp2 { get; set; }
        public int? GprsParamHostPort2 { get; set; }

        [StringLength(15)]
        public string GprsParamHostIp3 { get; set; }
        public int? GprsParamHostPort3 { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public User Insertuser { get; set; }
        public User Lastupdateuser { get; set; }
        public Constant StatusNavigation { get; set; }
        public ICollection<Terminal> Terminal { get; set; }
    }
}
