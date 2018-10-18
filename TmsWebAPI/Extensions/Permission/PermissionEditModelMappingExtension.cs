using CommonTypes;
using CommonTypes.Page;
using System;
using System.Collections.Generic;
using System.Linq;
using TmsWebAPI.Infrastructure;
using Verisoft.Applications.BackOffice.Extensions;
using Verisoft.Applications.BackOffice.Models.Permission;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Extensions.Permission
{
    public static class PermissionEditModelMappingExtension
    {
        public static IEnumerable<PermissionGridModel> ToGridModel(this IPagedList<Verisoft.EntityLibrary.Model.Permission> entity)
        {
            return entity.MapTo<IEnumerable<Verisoft.EntityLibrary.Model.Permission>, IEnumerable<PermissionGridModel>>();
        }

        public static PermissionEditModel ToModel(this Verisoft.EntityLibrary.Model.Permission entity)
        {
            return entity.MapTo<Verisoft.EntityLibrary.Model.Permission, PermissionEditModel>();
        }

        public static Verisoft.EntityLibrary.Model.Permission ToEntity(this PermissionEditModel model)
        {
            var permission = model.MapTo<PermissionEditModel, Verisoft.EntityLibrary.Model.Permission>();
            permission.Insertdate = DateTime.Now;
            permission.InsertuserId = UserProfile.Current.UserID; 
            return permission;
        }

        public static Verisoft.EntityLibrary.Model.Permission ToEntity(this PermissionEditModel model, Verisoft.EntityLibrary.Model.Permission destination)
        {
            var permission = model.MapTo(destination);
            permission.Lastupdatedate = DateTime.Now;
            permission.LastupdateuserId = UserProfile.Current.UserID;
            return permission;
        }

        public static List<PermissionModel> PreparePermissionModel(IUnitOfWork unitOfWork, Enums.PermissionType permissionType, Enums.ObjectType objectType, int? objectId = null)
        {
            var permissionModels = new List<PermissionModel>();

            var permissions = unitOfWork.Repository<Verisoft.EntityLibrary.Model.Permission>().FindAllBy(r => r.PermissionTypeId == (int)permissionType && r.ObjecttypeId == (int)objectType && r.Status == (int)Enums.Flag.ACTIVE).OrderBy(r => r.Displayorder).ToList();

            var permissionDatas = unitOfWork.Repository<PermissionData>().FindAllBy(r => r.ObjectId == objectId);

            if (permissions.Any())
            {
                foreach (var permission in permissions)
                {
                    var permissionData = permissionDatas.FirstOrDefault(r => r.PermissionId == permission.PermissionId);

                    var permissionModel = new PermissionModel
                    {
                        PERMISSION_ID = permission.PermissionId,
                        NAME = permission.Name,
                        DISPLAYORDER = permission.Displayorder
                    };

                    foreach (var permissionProperty in permission.PermissionProperty)
                    {
                        permissionModel.PERMISSION_PROPERTIES.Add(new PermissionPropertyModel
                        {
                            PERMISSION_PROPERTY_ID = permissionProperty.PermissionPropertyId,
                            PERMISSION_ID = permissionProperty.PermissionId,
                            OBJECTTYPE_ID = (int)objectType,
                            NAME = permissionProperty.Name,
                            VALUE = permissionProperty.Value,
                            DISABLED = permissionProperty.Status == (int)Enums.Flag.INACTIVE,
                            CHECKED = permissionData != null && (permissionData.Value[0] & Encode.HexStringToByteArray(permissionProperty.Value, false)[0]) == Encode.HexStringToByteArray(permissionProperty.Value, false)[0]
                        });
                    }
                    permissionModels.Add(permissionModel);
                }
            }
            return permissionModels;
        }

        public static void AddPermissionDataToPermissonDataRepository(IUnitOfWork unitOfWork, IList<PermissionModel> permissionModels, Enums.ObjectType objectType, int objectId)
        {
            if (!permissionModels.Any())
                return;

            foreach (var permissionModel in permissionModels.Where(r => r.PERMISSION_PROPERTIES.Any(s => s.VALUE != null)))
            {
                var permissions = new List<string>();
                foreach (var permissionPropertyModel in permissionModel.PERMISSION_PROPERTIES.Where(r => r.VALUE != null))
                {
                    permissions.Add(permissionPropertyModel.VALUE);
                }
                var permissionData = new PermissionData
                {
                    ObjecttypeId = (int)objectType,
                    ObjectId = objectId,
                    PermissionId = permissionModel.PERMISSION_ID,
                    Value = Utils.PreparePermissionFromString(permissions.ToArray()),
                    Insertdate = DateTime.Now,
                    InsertuserId = UserProfile.Current.UserID
                };
                unitOfWork.Repository<PermissionData>().Add(permissionData);
            }
        }

        public static void DeletePermissionDataFromPermissionDataRepository(IUnitOfWork unitOfWork, Enums.ObjectType objectType, int objectId)
        {
            var permissionDataDelete = unitOfWork.Repository<PermissionData>().FindAllBy(r => r.ObjecttypeId == (int)objectType && r.ObjectId == objectId);
            if (permissionDataDelete.Any())
            {
                foreach (var permissionData in permissionDataDelete)
                {
                    unitOfWork.Repository<PermissionData>().Delete(permissionData);
                }
            }
        }
    }
}