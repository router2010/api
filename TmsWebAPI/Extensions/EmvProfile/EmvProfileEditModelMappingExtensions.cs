using CommonTypes.Page;
using Verisoft.EntityLibrary;
using System;
using System.Collections.Generic;
using Verisoft.Applications.BackOffice.Models.EmvProfile;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.Applications.BackOffice.Extensions;

namespace TmsWebAPI.Extensions.EmvProfile
{
    public static class EmvProfileEditModelMappingExtensions
    {
        public static IEnumerable<EmvProfileGridModel> ToGridModel(this IPagedList<Verisoft.EntityLibrary.Model.EmvProfile> entity)
        {
            return entity.MapTo<IEnumerable<Verisoft.EntityLibrary.Model.EmvProfile>, IEnumerable<EmvProfileGridModel>>();
        }

        public static EmvProfileEditModel ToModel(this Verisoft.EntityLibrary.Model.EmvProfile entity)
        {
            return entity.MapTo<Verisoft.EntityLibrary.Model.EmvProfile, EmvProfileEditModel>();
        }

        public static Verisoft.EntityLibrary.Model.EmvProfile ToEntity(this EmvProfileEditModel model)
        {
            var emvProfile = model.MapTo<EmvProfileEditModel, Verisoft.EntityLibrary.Model.EmvProfile>();
            emvProfile.Insertdate = DateTime.Now;
            emvProfile.InsertuserId = UserProfile.Current.UserID;
            return emvProfile;
        }

        public static Verisoft.EntityLibrary.Model.EmvProfile ToEntity(this EmvProfileEditModel model, Verisoft.EntityLibrary.Model.EmvProfile destination)
        {
            var emvProfile = model.MapTo(destination);
            emvProfile.Lastupdatedate = DateTime.Now;
            emvProfile.LastupdateuserId = UserProfile.Current.UserID;
            return emvProfile;
        }
    }
}