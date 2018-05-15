using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Merchant
    {
        public Merchant()
        {
            Terminal = new HashSet<Terminal>();
        }

        [Key]
        public int MerchantId { get; set; }

        [Required]
        [StringLength(15)]
        public string MerchantCode { get; set; }

        [Required]
        [StringLength(40)]
        public string Name { get; set; }

        [Required]
        [StringLength(40)]
        public string Dba { get; set; }
        
        public int Mcg { get; set; }

        [Required]
        [StringLength(4)]
        public string Mcc { get; set; }

        [StringLength(400)]
        public string Slogan { get; set; }

        [StringLength(1000)]
        public string Message { get; set; }
        public DateTime? Startdate { get; set; }
        public DateTime? Enddate { get; set; }

        [StringLength(1000)]
        public string OtherMessage { get; set; }
        public int PaymentDelayTypeId { get; set; }
        public short? PaymentTypeValue { get; set; }

        [StringLength(50)]
        public string AccountNumber { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public User Insertuser { get; set; }
        public User Lastupdateuser { get; set; }
        public MerchantCategoryGroup McgNavigation { get; set; }
        public Constant PaymentDelayType { get; set; }
        public Constant StatusNavigation { get; set; }
        public ICollection<Terminal> Terminal { get; set; }
    }
}
