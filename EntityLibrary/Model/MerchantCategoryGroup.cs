using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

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

        [Key]
        public int MccGroupId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(10)]
        public string ShortName { get; set; }
        public int Status { get; set; }

        public Constant StatusNavigation { get; set; }
        public ICollection<Merchant> Merchant { get; set; }
        public ICollection<MerchantCategoryCode> MerchantCategoryCode { get; set; }
        public ICollection<Terminal> Terminal { get; set; }
        public ICollection<TerminalAcquirerMap> TerminalAcquirerMap { get; set; }
    }
}
