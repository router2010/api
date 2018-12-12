using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class PermissionData
    {
        public int PermissionDataId { get; set; }
        public int ObjecttypeId { get; set; }
        public int ObjectId { get; set; }
        public int PermissionId { get; set; }
        public byte[] Value { get; set; }
        public DateTime Insertdate { get; set; }
        public int? InsertuserId { get; set; }

        public virtual User Insertuser { get; set; }
        public virtual Constant Objecttype { get; set; }
        public virtual Permission Permission { get; set; }
    }
}
