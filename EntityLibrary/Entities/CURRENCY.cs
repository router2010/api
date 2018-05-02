using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class CURRENCY
    {
        [Key]
        public int CURRENCY_ID { get; set; }
        public string NAME { get; set; }
        public string ALPHABETICCODE { get; set; }
        public string NUMERICCODE { get; set; }
        public string MINORUNIT { get; set; }
        public bool ISFUNDYESNO { get; set; }
        public DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }
        public int STATUS { get; set; }


        public virtual CONSTANT CONSTANT { get; set; }
        public virtual USER USER { get; set; }
        public virtual USER USER1 { get; set; }

    }
}
