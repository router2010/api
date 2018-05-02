using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class VEOD
    {
        [Key]
        public int TERMINAL_ID { get; set; }
        public int? MAX_AUTH_COUNT { get; set; }
        public bool? AUTO_EOD_STATUS { get; set; }
        public int? AUTO_EOD_TIME { get; set; }
        public int? AUTO_EOD_TRY_COUNT { get; set; }
        public int? AUTO_EOD_TRY_PERIOD { get; set; }
        public int? WAITING_TIME { get; set; }
        public DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public DateTime? LASTUPDATEDATE { get; set; }
        public int? LASTUPDATEUSER_ID { get; set; }

        //public virtual VTERM VTERM { get; set; }
    }
}
