using CommonTypes;
using System.Collections.Generic;
using System.Linq;
using Verisoft.EntityLibrary;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Permission.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Permission.Atom
{
    public class PermissionDataService : GenericRepository<PermissionData>, IPermissionDataRepository
    {
        public PermissionDataService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {

        }
        public IList<PermissionDataModel> GetPermissionDataByObjectType(Enums.ObjectType objectType)
        {
            return (from permissionData in Context.PermissionData
                    join permission in Context.Permission on permissionData.PermissionId equals permission.PermissionId
                    orderby permission.Displayorder
                    where permissionData.ObjecttypeId == (int)objectType
                    select new PermissionDataModel
                    {
                        OBJECT_ID = permissionData.ObjectId,
                        DISPLAYORDER = permission.Displayorder,
                        VALUE = permissionData.Value
                    }).ToList();
        }

        public IList<PermissionDataModel> GetPermissionDataByObjectTypeAndObjectId(Enums.ObjectType objectType, int objectId)
        {
            return (from permissionData in Context.PermissionData
                    join permission in Context.Permission on permissionData.PermissionId equals permission.PermissionId
                    orderby permission.Displayorder
                    where permissionData.ObjecttypeId == (int)objectType && permissionData.ObjectId == objectId
                    select new PermissionDataModel
                    {
                        OBJECT_ID = permissionData.ObjectId,
                        DISPLAYORDER = permission.Displayorder,
                        VALUE = permissionData.Value
                    }).ToList();
        }
    }
}