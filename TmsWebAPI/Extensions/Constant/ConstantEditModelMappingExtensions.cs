using CommonTypes.Page;
using System;
using System.Collections.Generic;
using Verisoft.Applications.BackOffice.Models.Constant;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.Applications.BackOffice.Extensions;

namespace TmsWebAPI.Extensions.Constant
{
    public static class ConstantEditModelMappingExtensions
    { 
        public static IEnumerable<ConstantGridModel> ToGridModel(this IPagedList<Verisoft.EntityLibrary.Model.Constant> entity)
        {
            return entity.MapTo<IEnumerable<Verisoft.EntityLibrary.Model.Constant>, IEnumerable<ConstantGridModel>>();
        }

        public static ConstantEditModel ToModel(this Verisoft.EntityLibrary.Model.Constant entity)
        {
            return entity.MapTo<Verisoft.EntityLibrary.Model.Constant, ConstantEditModel>();
        }

        public static Verisoft.EntityLibrary.Model.Constant ToEntity(this ConstantEditModel model)
        {
            var constant = model.MapTo<ConstantEditModel, Verisoft.EntityLibrary.Model.Constant>();
            constant.Insertdate = DateTime.Now;
            constant.InsertuserId = UserProfile.Current.UserID;
            return constant;
        }

        public static Verisoft.EntityLibrary.Model.Constant ToEntity(this ConstantEditModel model, Verisoft.EntityLibrary.Model.Constant destination)
        {
            var constant = model.MapTo(destination);
            constant.Lastupdatedate = DateTime.Now;
            constant.LastupdateuserId = UserProfile.Current.UserID;
            return constant;
        }
    }
}