using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLibrary
{
    public partial class PERMISSION_DATA
    {
        [Key]
        public int PERMISSION_DATA_ID { get; set; }
        public int OBJECTTYPE_ID { get; set; }
        public int OBJECT_ID { get; set; }
        public int PERMISSION_ID { get; set; }
        public byte[] VALUE { get; set; }
        public DateTime INSERTDATE { get; set; }
        public int? INSERTUSER_ID { get; set; }


        public virtual CONSTANT CONSTANT { get; set; }
        public virtual PERMISSION PERMISSION { get; set; }
        public virtual USER USER { get; set; }
    }
}
