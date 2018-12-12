using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class UserRolePageMap
    {
        public long UserRolePageMapId { get; set; }
        public short UserRoleId { get; set; }
        public short PageId { get; set; }
        public int PermissionId { get; set; }

        public virtual Page Page { get; set; }
        public virtual Constant Permission { get; set; }
        public virtual UserRole UserRole { get; set; }
    }
}
