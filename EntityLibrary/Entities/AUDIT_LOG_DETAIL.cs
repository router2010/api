using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class AUDIT_LOG_DETAIL
    {
        [Key]
        public long AUDIT_LOG_DETAIL_ID { get; set; }
        public long AUDIT_LOG_ID { get; set; }
        public string PROPERTYNAME { get; set; }
        public string ORIGINALVALUE { get; set; }
        public string NEWVALUE { get; set; }

        public virtual AUDIT_LOG AUDIT_LOG { get; set; }

    }
}
