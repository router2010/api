using CommonTypes.Page;
using System;
using System.Collections.Generic;
using Verisoft.Applications.BackOffice.Extensions;
using Verisoft.Applications.BackOffice.Models.Acquirer;
using Verisoft.CommonModules.CommonTypes;

namespace TmsWebAPI.Extensions.Acquirer
{
    public static class AcquirerEditModelMappingExtensions
    {
        public static IEnumerable<AcquirerGridModel> ToGridModel(this IPagedList<Verisoft.EntityLibrary.Model.Acquirer> entity)
        {
            return entity.MapTo<IEnumerable<Verisoft.EntityLibrary.Model.Acquirer>, IEnumerable<AcquirerGridModel>>();
        }

        public static AcquirerEditModel ToModel(this Verisoft.EntityLibrary.Model.Acquirer entity)
        {
            return entity.MapTo<Verisoft.EntityLibrary.Model.Acquirer, AcquirerEditModel>();
        }

        public static Verisoft.EntityLibrary.Model.Acquirer ToEntity(this AcquirerEditModel model)
        {
            var acquirer = model.MapTo<AcquirerEditModel, Verisoft.EntityLibrary.Model.Acquirer>();
            acquirer.Insertdate = DateTime.Now;
            acquirer.InsertuserId = UserProfile.Current.UserID;
            return acquirer;
        }

        public static Verisoft.EntityLibrary.Model.Acquirer ToEntity(this AcquirerEditModel model, Verisoft.EntityLibrary.Model.Acquirer destination)
        {
            var acquirer =  model.MapTo(destination);
            acquirer.Lastupdatedate = DateTime.Now;
            acquirer.LastupdateuserId = UserProfile.Current.UserID;
            return acquirer;
        }
    }
}