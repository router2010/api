using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class COPYBIN
    {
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
            public DateTime INSERTDATE { get; set; }
            public int INSERTUSER_ID { get; set; }
            public DateTime? LASTUPDATEDATE { get; set; }
            public int? LASTUPDATEUSER_ID { get; set; }
            public int? STATUS { get; set; }

    }
}
