using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{  
    public partial class ACQ_ISS_BANK
    {

        public ACQ_ISS_BANK()
        {
            this.VTERM_ACQ_BANK = new HashSet<VTERM_ACQ_BANK>();
        }
        [Key]
        public int ACQ_ISS_BANK_ID { get; set; }
        public string ACQ_ISS_BANK_NAME { get; set; }

        public virtual ICollection<VTERM_ACQ_BANK> VTERM_ACQ_BANK { get; set; }
    }
}
