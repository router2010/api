using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class MerchantCategoryCode
    {
        [Key]
        public int MerchantCategoryCodeId { get; set; }
        public int? MerchantCategoryGroupId { get; set; }

        [Required]
        [StringLength(4)]
        public string Categorycode { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; }
        public short? RiskLevel { get; set; }
        public int Status { get; set; }

        public MerchantCategoryGroup MerchantCategoryGroup { get; set; }
        public Constant StatusNavigation { get; set; }
    }
}
