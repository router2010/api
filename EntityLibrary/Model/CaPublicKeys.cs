using System;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class CaPublicKeys
    {
        [Key]
        public int CaPublicKeysId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        [StringLength(10)]
        public string CapkRid { get; set; }

        [Required]
        [StringLength(2)]
        public string CapkIndex { get; set; }

        [Required]
        [StringLength(2)]
        public string CapkAlgorithmIndicator { get; set; }

        [Required]
        [StringLength(600)]
        public string CapkModulus { get; set; }

        [Required]
        [StringLength(6)]
        public string CapkExponent { get; set; }

        [StringLength(40)]
        public string CapkChecksum { get; set; }

        [Required]
        [StringLength(2)]
        public string CapkHashAlgorithmIndicator { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public User Insertuser { get; set; }
        public User Lastupdateuser { get; set; }
        public Constant StatusNavigation { get; set; }
    }
}
