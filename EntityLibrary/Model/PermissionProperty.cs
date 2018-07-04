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

        public User Insertuser { get; set; }
        public User Lastupdateuser { get; set; }
        public Permission Permission { get; set; }
        public Constant StatusNavigation { get; set; }
    }
}
