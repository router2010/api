using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Page
    {
        public Page()
        {
            PagePermission = new HashSet<PagePermission>();
            UserRolePageMap = new HashSet<UserRolePageMap>();
        }

        public short PageId { get; set; }
        public short ParentId { get; set; }
        public string Name { get; set; }
        public string AreaName { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string ActionId { get; set; }
        public short? OrderNo { get; set; }
        public int? ParentOrderBy { get; set; }
        public string IconLeft { get; set; }
        public string IconRight { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lasupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual Constant StatusNavigation { get; set; }
        public virtual ICollection<PagePermission> PagePermission { get; set; }
        public virtual ICollection<UserRolePageMap> UserRolePageMap { get; set; }
    }
}
