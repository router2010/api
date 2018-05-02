using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class RESPONSE_DATA
    {
        [Key]
        public int RESPONSE_DATA_ID { get; set; }
        public int? TERMINAL_ID { get; set; }
        public int TABLE_TYPE_ID { get; set; }
        public int PART { get; set; }
        public byte[] DATA { get; set; }
        public int DATA_LENGHT { get; set; }
        public DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }


        public virtual CONSTANT CONSTANT { get; set; }
        public virtual TERMINAL TERMINAL { get; set; }
        public virtual USER USER { get; set; }
        public virtual USER USER1 { get; set; }
    }
}
