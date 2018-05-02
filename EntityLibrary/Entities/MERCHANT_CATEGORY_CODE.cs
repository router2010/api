using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class MERCHANT_CATEGORY_CODE
    {
        [Key]
        public int MERCHANT_CATEGORY_CODE_ID { get; set; }
        public int? MERCHANT_CATEGORY_GROUP_ID { get; set; }
        public string CATEGORYCODE { get; set; }
        public string NAME { get; set; }
        public short? RISK_LEVEL { get; set; }
        public int STATUS { get; set; }


        public virtual CONSTANT CONSTANT { get; set; }
        public virtual MERCHANT_CATEGORY_GROUP MERCHANT_CATEGORY_GROUP { get; set; }
    }
}
