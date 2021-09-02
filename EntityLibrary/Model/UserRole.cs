using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class UserRole
    {
        public UserRole()
        {
            User = new HashSet<User>();
            UserRolePageMap = new HashSet<UserRolePageMap>();
        }

        public short UserRoleId { get; set; }
        public string Name { get; set; }
        public int? UsertypeId { get; set; }
        public DateTime Insertdate { get; set; }
        public int? InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual Constant StatusNavigation { get; set; }
        public virtual Constant Usertype { get; set; }
        public virtual ICollection<User> User { get; set; }
        public virtual ICollection<UserRolePageMap> UserRolePageMap { get; set; }
    }
}
