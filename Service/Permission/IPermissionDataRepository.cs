using CommonTypes;
using System.Collections.Generic;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Permission.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Permission
{
    public interface IPermissionDataRepository : IGenericRepository<PermissionData>
    {
        IList<PermissionDataModel> GetPermissionDataByObjectType(Enums.ObjectType objectType);
        IList<PermissionDataModel> GetPermissionDataByObjectTypeAndObjectId(Enums.ObjectType objectType, int objectId);
    }
}