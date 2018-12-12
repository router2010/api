using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Permission
    {
        public Permission()
        {
            PermissionData = new HashSet<PermissionData>();
            PermissionProperty = new HashSet<PermissionProperty>();
        }

        public int PermissionId { get; set; }
        public int PermissionTypeId { get; set; }
        public int ObjecttypeId { get; set; }
        public string Name { get; set; }
        public int Displayorder { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual Constant Objecttype { get; set; }
        public virtual Constant PermissionType { get; set; }
        public virtual Constant StatusNavigation { get; set; }
        public virtual ICollection<PermissionData> PermissionData { get; set; }
        public virtual ICollection<PermissionProperty> PermissionProperty { get; set; }
    }
}
