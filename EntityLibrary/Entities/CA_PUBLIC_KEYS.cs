using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class CA_PUBLIC_KEYS
    {
        [Key]
        public int CA_PUBLIC_KEYS_ID { get; set; }
        public string NAME { get; set; }
        public string CAPK_RID { get; set; }
        public string CAPK_INDEX { get; set; }
        public string CAPK_ALGORITHM_INDICATOR { get; set; }
        public string CAPK_MODULUS { get; set; }
        public string CAPK_EXPONENT { get; set; }
        public string CAPK_CHECKSUM { get; set; }
        public string CAPK_HASH_ALGORITHM_INDICATOR { get; set; }
        public DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }
        public int STATUS { get; set; }

        public virtual USER USER { get; set; }
        public virtual USER USER1 { get; set; }
        public virtual CONSTANT CONSTANT { get; set; }
    }
}
