using CommonTypes.Page;
using System;
using System.Collections.Generic;
using Verisoft.Applications.BackOffice.Extensions;
using Verisoft.Applications.BackOffice.Models.Bins;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;

namespace TmsWebAPI.Extensions.Bins
{
    public static class BinEditModelMappingExtension
    {
        public static IEnumerable<BinGridModel> ToGridModel(this IPagedList<Bin> entity)
        {
            return entity.MapTo<IEnumerable<Bin>, IEnumerable<BinGridModel>>();
        }

        public static BinEditModel ToModel(this Bin entity)
        {
            return entity.MapTo<Bin, BinEditModel>();
        }

        public static Bin ToEntity(this BinEditModel model)
        {
            var bin = model.MapTo<BinEditModel, Bin>();
            bin.Insertdate = DateTime.Now;
            bin.InsertuserId = UserProfile.Current.UserID;            
            return bin;
        }

        public static Bin ToEntity(this BinEditModel model, Bin destination)
        {
            var bin = model.MapTo(destination);
            bin.Lastupdatedate = DateTime.Now;
            bin.LastupdateuserId = UserProfile.Current.UserID; 
            return bin;
        }
    }
}