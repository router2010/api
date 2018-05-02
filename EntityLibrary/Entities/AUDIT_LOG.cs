using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class AUDIT_LOG
    {
        public AUDIT_LOG()
        {
            this.AUDIT_LOG_DETAIL = new HashSet<AUDIT_LOG_DETAIL>();
        }
        [Key]
        public long AUDIT_LOG_ID { get; set; }
        public Nullable<int> USER_ID { get; set; }
        public System.DateTime EVENTDATEUTC { get; set; }
        public string EVENTTYPE { get; set; }
        public string TYPEFULLNAME { get; set; }
        public string PRIMARY_KEY_ID { get; set; }

        public virtual USER USER { get; set; }
        public virtual ICollection<AUDIT_LOG_DETAIL> AUDIT_LOG_DETAIL { get; set; }
    }
}
