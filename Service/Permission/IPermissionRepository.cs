using CommonTypes.Page;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Permission
{
    public interface IPermissionRepository : IGenericRepository<Verisoft.EntityLibrary.Model.Permission>
    {
        IPagedList<Verisoft.EntityLibrary.Model.Permission> GetAllPermission(int pageIndex = 0, int pageSize = int.MaxValue, int permissionTypeId = 0, int? objectTyeId = null, string name = null, int? status = null);
    }
}