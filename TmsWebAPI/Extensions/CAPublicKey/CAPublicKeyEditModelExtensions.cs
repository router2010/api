using CommonTypes.Page;
using System;
using System.Collections.Generic;
using Verisoft.Applications.BackOffice.Extensions;
using Verisoft.Applications.BackOffice.Models.CAPublicKey;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;

namespace TmsWebAPI.Extensions.CAPublicKey
{
    public static class CAPublicKeyEditModelExtensions
    {
        public static IEnumerable<CAPublicKeyGridModel> ToGridModel(this IPagedList<CaPublicKeys> entity)
        {
            return entity.MapTo<IEnumerable<CaPublicKeys>, IEnumerable<CAPublicKeyGridModel>>();
        }

        public static CAPublicKeyEditModel ToModel(this CaPublicKeys entity)
        {
            return entity.MapTo<CaPublicKeys, CAPublicKeyEditModel>();
        }

        public static CaPublicKeys ToEntity(this CAPublicKeyEditModel model)
        {
            var caPublicKeys = model.MapTo<CAPublicKeyEditModel, CaPublicKeys>();
            caPublicKeys.Insertdate = DateTime.Now;
            caPublicKeys.InsertuserId = UserProfile.Current.UserID;
            return caPublicKeys;
        }

        public static CaPublicKeys ToEntity(this CAPublicKeyEditModel model, CaPublicKeys destination)
        {
            var caPublicKeys = model.MapTo(destination);
            caPublicKeys.Lastupdatedate = DateTime.Now;
            caPublicKeys.LastupdateuserId = UserProfile.Current.UserID;
            return caPublicKeys;
        }
    }
}