using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class MerchantCategoryGroup
    {
        public MerchantCategoryGroup()
        {
            Merchant = new HashSet<Merchant>();
            MerchantCategoryCode = new HashSet<MerchantCategoryCode>();
            Terminal = new HashSet<Terminal>();
            TerminalAcquirerMap = new HashSet<TerminalAcquirerMap>();
        }

        public int MccGroupId { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public short Displayorder { get; set; }
        public int Status { get; set; }

        public virtual Constant StatusNavigation { get; set; }
        public virtual ICollection<Merchant> Merchant { get; set; }
        public virtual ICollection<MerchantCategoryCode> MerchantCategoryCode { get; set; }
        public virtual ICollection<Terminal> Terminal { get; set; }
        public virtual ICollection<TerminalAcquirerMap> TerminalAcquirerMap { get; set; }
    }
}
