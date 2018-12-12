using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class PermissionProperty
    {
        public int PermissionPropertyId { get; set; }
        public int PermissionId { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual Permission Permission { get; set; }
        public virtual Constant StatusNavigation { get; set; }
    }
}
