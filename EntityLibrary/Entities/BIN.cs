using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verisoft.EntityLibrary;

namespace EntityLibrary
{
    public partial class BIN
    {
        public BIN()
        {
           // this.VTERM = new HashSet<VTERM>();
        }
        [Key]
        public int BIN_ID { get; set; }
        public int ISSUER_ID { get; set; }
        public int? ACQUIRER_ID { get; set; }
        public int BRAND_ID { get; set; }
        public int SHARED_BRAND_ID { get; set; }
        public int CARD_TYPE_ID { get; set; }
        public string NAME { get; set; }
        public string BIN_NUMBER { get; set; }
        public int? BRAND_SHARE { get; set; }
        public System.DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public Nullable<System.DateTime> LASTUPDATEDATE { get; set; }
        public Nullable<int> LASTUPDATEUSER_ID { get; set; }
        public Nullable<int> STATUS { get; set; }

        public virtual ACQUIRER ACQUIRER { get; set; }
        public virtual CONSTANT CONSTANT { get; set; }
        public virtual CONSTANT CONSTANT1 { get; set; }
        public virtual CONSTANT CONSTANT2 { get; set; }
        public virtual USER USER { get; set; }
        public virtual ISSUER ISSUER { get; set; }
        public virtual USER USER1 { get; set; }
        public virtual CONSTANT CONSTANT3 { get; set; }
        public virtual CONSTANT CONSTANT4 { get; set; }
       
    }
}
