using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Permission
    {
        public Permission()
        {
            PermissionData = new HashSet<PermissionData>();
            PermissionProperty = new HashSet<PermissionProperty>();
        }

        [Key]
        public int PermissionId { get; set; }
        public int PermissionTypeId { get; set; }
        public int ObjecttypeId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        public int Displayorder { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public User Insertuser { get; set; }
        public User Lastupdateuser { get; set; }
        public Constant Objecttype { get; set; }
        public Constant PermissionType { get; set; }
        public Constant StatusNavigation { get; set; }
        public ICollection<PermissionData> PermissionData { get; set; }
        public ICollection<PermissionProperty> PermissionProperty { get; set; }
    }
}
