using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class MERCHANT_CATEGORY_GROUP
    {
        public MERCHANT_CATEGORY_GROUP()
        {
            this.MERCHANT = new HashSet<MERCHANT>();
            this.MERCHANT_CATEGORY_CODE = new HashSet<MERCHANT_CATEGORY_CODE>();
            this.TERMINAL_ACQUIRER_MAP = new HashSet<TERMINAL_ACQUIRER_MAP>();
            this.TERMINAL = new HashSet<TERMINAL>();
        }
        [Key]
        public int MCC_GROUP_ID { get; set; }
        public string NAME { get; set; }
        public string SHORT_NAME { get; set; }
        public int STATUS { get; set; }


        public virtual CONSTANT CONSTANT { get; set; }
        public virtual ICollection<MERCHANT> MERCHANT { get; set; }
        public virtual ICollection<MERCHANT_CATEGORY_CODE> MERCHANT_CATEGORY_CODE { get; set; }
        public virtual ICollection<TERMINAL_ACQUIRER_MAP> TERMINAL_ACQUIRER_MAP { get; set; }
        public virtual ICollection<TERMINAL> TERMINAL { get; set; }
    }
}
