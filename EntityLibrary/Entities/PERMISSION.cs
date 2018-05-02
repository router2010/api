using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class PERMISSION
    {
        public PERMISSION()
        {
            this.PERMISSION_DATA = new HashSet<PERMISSION_DATA>();
            this.PERMISSION_PROPERTY = new HashSet<PERMISSION_PROPERTY>();
        }

        [Key]
        public int PERMISSION_ID { get; set; }
        public int PERMISSION_TYPE_ID { get; set; }
        public int OBJECTTYPE_ID { get; set; }
        public string NAME { get; set; }
        public int DISPLAYORDER { get; set; }
        public System.DateTime INSERTDATE { get; set; }
        public int INSERTUSER_ID { get; set; }
        public Nullable<System.DateTime> LASTUPDATEDATE { get; set; }
        public Nullable<int> LASTUPDATEUSER_ID { get; set; }
        public int STATUS { get; set; }
        public virtual CONSTANT CONSTANT { get; set; }
        public virtual CONSTANT CONSTANT1 { get; set; }
        public virtual CONSTANT CONSTANT2 { get; set; }
        public virtual ICollection<PERMISSION_DATA> PERMISSION_DATA { get; set; }
        public virtual USER USER { get; set; }
        public virtual USER USER1 { get; set; }
        public virtual ICollection<PERMISSION_PROPERTY> PERMISSION_PROPERTY { get; set; }
    }
}
