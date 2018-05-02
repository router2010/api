using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class COMMISSION
    {
        [Key]
        public int COMMISSION_ID { get; set; }
        public int OBJECTTYPE_ID { get; set; }
        public int OBJECT_ID { get; set; }
        public int BRAND_ID { get; set; }
        public int PRODUCT_TYPE_ID { get; set; }
        public decimal COMMISSION_RATE { get; set; }
        public decimal? THRESHOLD { get; set; }
        public DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }

        public virtual CONSTANT CONSTANT { get; set; }
        public virtual CONSTANT CONSTANT1 { get; set; }
        public virtual USER USER { get; set; }
        public virtual USER USER1 { get; set; }
    }
}
