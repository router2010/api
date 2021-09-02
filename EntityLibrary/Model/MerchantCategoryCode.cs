using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class MerchantCategoryCode
    {
        public int MerchantCategoryCodeId { get; set; }
        public int? MerchantCategoryGroupId { get; set; }
        public string Categorycode { get; set; }
        public string Name { get; set; }
        public short? RiskLevel { get; set; }
        public int Status { get; set; }

        public virtual MerchantCategoryGroup MerchantCategoryGroup { get; set; }
        public virtual Constant StatusNavigation { get; set; }
    }
}
