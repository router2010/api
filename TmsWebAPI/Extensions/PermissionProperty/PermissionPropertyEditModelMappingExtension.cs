using CommonTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using Verisoft.Applications.BackOffice.Extensions;
using Verisoft.Applications.BackOffice.Models.PermissionProperty;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Extensions.PermissionProperty
{
    public static class PermissionPropertyEditModelMappingExtension
    {
        public static PermissionPropertyEditModel ToModel(this Verisoft.EntityLibrary.Model.PermissionProperty entity)
        {
            return entity.MapTo<Verisoft.EntityLibrary.Model.PermissionProperty, PermissionPropertyEditModel>();
        }

        public static Verisoft.EntityLibrary.Model.PermissionProperty ToEntity(this PermissionPropertyEditModel model)
        {
            var permissionProperty = model.MapTo<PermissionPropertyEditModel, Verisoft.EntityLibrary.Model.PermissionProperty>();
            permissionProperty.Insertdate = DateTime.Now;
            permissionProperty.InsertuserId = UserProfile.Current.UserID;
            return permissionProperty;
        }

        public static Verisoft.EntityLibrary.Model.PermissionProperty ToEntity(this PermissionPropertyEditModel model, Verisoft.EntityLibrary.Model.PermissionProperty destination)
        {
            var permissionProperty = model.MapTo(destination);
            permissionProperty.Lastupdatedate = DateTime.Now;
            permissionProperty.LastupdateuserId = UserProfile.Current.UserID;
            return permissionProperty;
        }

        public static List<PermissionPropertyEditModel> PreparePermissionPropertyEditModel(IUnitOfWork unitOfWork, int? permissionId = null)
        {
            var permissionPropertyEditModels = new List<PermissionPropertyEditModel>();

            if (permissionId.HasValue)
            {
                var permissionProperties = unitOfWork.Repository<Verisoft.EntityLibrary.Model.PermissionProperty>().FindAllBy(r => r.PermissionId == permissionId);
                if (permissionProperties.Any())
                {
                    foreach (var permissionProperty in permissionProperties)
                    {
                        permissionPropertyEditModels.Add(new PermissionPropertyEditModel
                        {
                            PERMISSION_PROPERTY_ID = permissionProperty.PermissionPropertyId,
                            PERMISSION_ID = permissionProperty.PermissionId,
                            VALUE = permissionProperty.Value,
                            NAME = permissionProperty.Name,
                            STATUS = permissionProperty.Status
                        });
                    }
                }
            }

            else
            {
                permissionPropertyEditModels.Add(new PermissionPropertyEditModel
                {
                    VALUE = "01",
                    NAME = "RFU",
                    STATUS = (int)Enums.Flag.INACTIVE
                });

                permissionPropertyEditModels.Add(new PermissionPropertyEditModel
                {
                    VALUE = "02",
                    NAME = "RFU",
                    STATUS = (int)Enums.Flag.INACTIVE
                });

                permissionPropertyEditModels.Add(new PermissionPropertyEditModel
                {
                    VALUE = "04",
                    NAME = "RFU",
                    STATUS = (int)Enums.Flag.INACTIVE
                });

                permissionPropertyEditModels.Add(new PermissionPropertyEditModel
                {
                    VALUE = "08",
                    NAME = "RFU",
                    STATUS = (int)Enums.Flag.INACTIVE
                });

                permissionPropertyEditModels.Add(new PermissionPropertyEditModel
                {
                    VALUE = "10",
                    NAME = "RFU",
                    STATUS = (int)Enums.Flag.INACTIVE
                });

                permissionPropertyEditModels.Add(new PermissionPropertyEditModel
                {
                    VALUE = "20",
                    NAME = "RFU",
                    STATUS = (int)Enums.Flag.INACTIVE
                });

                permissionPropertyEditModels.Add(new PermissionPropertyEditModel
                {
                    VALUE = "40",
                    NAME = "RFU",
                    STATUS = (int)Enums.Flag.INACTIVE
                });

                permissionPropertyEditModels.Add(new PermissionPropertyEditModel
                {
                    VALUE = "80",
                    NAME = "RFU",
                    STATUS = (int)Enums.Flag.INACTIVE
                });
            }

            return permissionPropertyEditModels;
        }
    }
}