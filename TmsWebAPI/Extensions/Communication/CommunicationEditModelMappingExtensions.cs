using CommonTypes.Page;
using System;
using System.Collections.Generic;
using Verisoft.Applications.BackOffice.Extensions;
using Verisoft.Applications.BackOffice.Models.Communication;
using Verisoft.CommonModules.CommonTypes;

namespace TmsWebAPI.Extensions.Communication
{
    public static class CommunicationEditModelMappingExtensions
    {
        public static IEnumerable<CommunicationGridModel> ToGridModel(this IPagedList<Verisoft.EntityLibrary.Model.Communication> entity)
        {
            return entity.MapTo<IEnumerable<Verisoft.EntityLibrary.Model.Communication>, IEnumerable<CommunicationGridModel>>();
        }

        public static CommunicationEditModel ToModel(this Verisoft.EntityLibrary.Model.Communication entity)
        {
            return entity.MapTo<Verisoft.EntityLibrary.Model.Communication, CommunicationEditModel>();
        }

        public static Verisoft.EntityLibrary.Model.Communication ToEntity(this CommunicationEditModel model)
        {
            var communication = model.MapTo<CommunicationEditModel, Verisoft.EntityLibrary.Model.Communication>();
            communication.Insertdate = DateTime.Now;
            communication.InsertuserId = UserProfile.Current.UserID;
            return communication;
        }

        public static Verisoft.EntityLibrary.Model.Communication ToEntity(this CommunicationEditModel model, Verisoft.EntityLibrary.Model.Communication destination)
        {
            var communication = model.MapTo(destination);
            communication.Lastupdatedate = DateTime.Now;
            communication.LastupdateuserId = UserProfile.Current.UserID;
            return communication;
        }
    }
}