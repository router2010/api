using CommonTypes.Page;
using System;
using System.Linq;
using Verisoft.EntityLibrary;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Permission.Atom
{
    public class PermissionService : GenericRepository<Verisoft.EntityLibrary.Model.Permission>, IPermissionRepository
    {
        public PermissionService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {

        }

        public IPagedList<Verisoft.EntityLibrary.Model.Permission> GetAllPermission(int pageIndex = 0, int pageSize = Int32.MaxValue, int permissionTypeId = 0, int? objectTyeId = null, string name = null, int? status = null)
        {
            var query = (from permission in Context.Permission
                         where
                             (permission.PermissionTypeId == permissionTypeId) &&
                             (!objectTyeId.HasValue || permission.ObjecttypeId == objectTyeId) &&
                             (string.IsNullOrEmpty(name) || permission.Name.Contains(name)) &&
                             (!status.HasValue || permission.Status == status)
                         select permission).OrderBy(r => r.Displayorder);

            return new PagedList<Verisoft.EntityLibrary.Model.Permission>(query, pageIndex, pageSize);
        }
    }
}