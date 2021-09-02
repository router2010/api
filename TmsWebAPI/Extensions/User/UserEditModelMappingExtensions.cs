using CommonModules.CommonType;
using CommonTypes;
using CommonTypes.Page;
using System;
using System.Collections.Generic;
using Verisoft.Applications.BackOffice.Extensions;
using Verisoft.Applications.BackOffice.Models.User;
using Verisoft.CommonModules.CommonTypes;

namespace TmsWebAPI.Extensions.User
{
    public static class UserEditModelMappingExtensions
    {
        public static IEnumerable<UserGridModel> ToGridModel(this IPagedList<Verisoft.EntityLibrary.Model.User> entity)
        {
            return entity.MapTo<IEnumerable<Verisoft.EntityLibrary.Model.User>, IEnumerable<UserGridModel>>();
        }

        public static UserEditModel ToModel(this Verisoft.EntityLibrary.Model.User entity)
        {
            return entity.MapTo<Verisoft.EntityLibrary.Model.User, UserEditModel>();
        }

        public static Verisoft.EntityLibrary.Model.User ToEntity(this UserEditModel model)
        {
            var user = model.MapTo<UserEditModel, Verisoft.EntityLibrary.Model.User>();
            user.Insertdate = DateTime.Now;
            user.InsertuserId = UserProfile.Current.UserID;

            if (UserProfile.Current.UserTypeId == (int)Enums.UserType.Administrator)
                user.UsertypeId = model.USERTYPE_ID.Value;
            else
                user.UsertypeId = (int)Enums.UserType.Normal;
            if (!string.IsNullOrEmpty(model.PASSWORD))
                user.Password = model.PASSWORD;

            return user;
        }

        public static Verisoft.EntityLibrary.Model.User ToEntity(this UserEditModel model, Verisoft.EntityLibrary.Model.User destination)
        {
            var user = model.MapTo(destination);
            user.Lastupdatedate = DateTime.Now;
            user.LastupdateuserId = UserProfile.Current.UserID;

            if (UserProfile.Current.UserTypeId == (int)Enums.UserType.Administrator)
                user.UsertypeId = model.USERTYPE_ID.Value;
            else
                user.UsertypeId = (int)Enums.UserType.Normal;
            if (!string.IsNullOrEmpty(model.PASSWORD))
                user.Password = PasswordHash.HashPassword(model.PASSWORD);

            return user;
        }
    }
}