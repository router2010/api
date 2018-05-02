using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class MERCHANT
    {
        public MERCHANT()
        {
            this.TERMINAL = new HashSet<TERMINAL>();
           // this.VTERM = new HashSet<VTERM>();
        }

        [Key]
        public int MERCHANT_ID { get; set; }
        public string MERCHANT_CODE { get; set; }
        public string NAME { get; set; }
        public string DBA { get; set; }
        public int MCG { get; set; }
        public string MCC { get; set; }
        public string SLOGAN { get; set; }
        public string MESSAGE { get; set; }
        public DateTime? STARTDATE { get; set; }
        public DateTime? ENDDATE { get; set; }
        public string OTHER_MESSAGE { get; set; }
        public int PAYMENT_DELAY_TYPE_ID { get; set; }
        public short? PAYMENT_TYPE_VALUE { get; set; }
        public string ACCOUNT_NUMBER { get; set; }
        public System.DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }
        public int STATUS { get; set; }


        public virtual CONSTANT CONSTANT { get; set; }
        public virtual CONSTANT CONSTANT1 { get; set; }
        public virtual USER USER { get; set; }
        public virtual USER USER1 { get; set; }
        public virtual MERCHANT_CATEGORY_GROUP MERCHANT_CATEGORY_GROUP { get; set; }
        public virtual ICollection<TERMINAL> TERMINAL { get; set; }
        //public virtual ICollection<VTERM> VTERM { get; set; }
    }
}
