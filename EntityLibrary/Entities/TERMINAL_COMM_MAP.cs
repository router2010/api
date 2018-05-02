using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class TERMINAL_COMM_MAP
    {
        [Key]
        public int TERMINAL_ID { get; set; }
        public int COMM_ID { get; set; }

        //public virtual VTERM VTERM { get; set; }
    }
}
