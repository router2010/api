using CommonTypes.Page;
using System;
using System.Collections.Generic;
using TmsWebAPI.Models.Issuer;
using Verisoft.CommonModules.CommonTypes;

namespace Verisoft.Applications.BackOffice.Extensions.Issuer
{
    public static class IssuerEditModelMappingExtensions
    {
        public static IEnumerable<IssuerGridModel> ToGridModel(this IPagedList<EntityLibrary.Model.Issuer> entity)
        {
            return entity.MapTo<IEnumerable<EntityLibrary.Model.Issuer>, IEnumerable<IssuerGridModel>>();
        }

        public static IssuerEditModel ToModel(this Verisoft.EntityLibrary.Model.Issuer entity)
        {
            return entity.MapTo<EntityLibrary.Model.Issuer, IssuerEditModel>();
        }

        public static EntityLibrary.Model.Issuer ToEntity(this IssuerEditModel model)
        {
            var issuer = model.MapTo<IssuerEditModel, Verisoft.EntityLibrary.Model.Issuer>();
            issuer.Insertdate = DateTime.Now;
            issuer.InsertuserId = UserProfile.Current.UserID;
            return issuer;
        }

        public static EntityLibrary.Model.Issuer ToEntity(this IssuerEditModel model, Verisoft.EntityLibrary.Model.Issuer destination)
        {
            var issuer = model.MapTo(destination);
            issuer.Lastupdatedate = DateTime.Now;
            issuer.LastupdateuserId = UserProfile.Current.UserID;
            return issuer;
        }
    }
}