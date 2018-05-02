using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class ISSUER
    {
        public ISSUER()
        {
            this.BIN = new HashSet<BIN>();
        }
        [Key]
        public int ISSUER_ID { get; set; }
        public string NAME { get; set; }
        public string DISPLAY_NAME { get; set; }
        public string SHORT_NAME { get; set; }
        public string ISSUER_CODE { get; set; }
        public DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }
        public int STATUS { get; set; }


        public virtual ICollection<BIN> BIN { get; set; }
        public virtual CONSTANT CONSTANT { get; set; }
        public virtual USER USER { get; set; }
        public virtual USER USER1 { get; set; }
    }
}
