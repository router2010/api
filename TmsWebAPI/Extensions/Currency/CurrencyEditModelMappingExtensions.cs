using CommonTypes.Page;
using Verisoft.EntityLibrary;
using System;
using System.Collections.Generic;
using Verisoft.Applications.BackOffice.Extensions;
using Verisoft.Applications.BackOffice.Models.Currency;
using Verisoft.CommonModules.CommonTypes;

namespace TmsWebAPI.Extensions.Currency
{
    public static class CurrencyEditModelMappingExtensions
    {
        public static IEnumerable<CurrencyGridModel> ToGridModel(this IPagedList<Verisoft.EntityLibrary.Model.Currency> entity)
        {
            return entity.MapTo<IEnumerable<Verisoft.EntityLibrary.Model.Currency>, IEnumerable<CurrencyGridModel>>();
        }

        public static CurrencyEditModel ToModel(this Verisoft.EntityLibrary.Model.Currency entity)
        {
            return entity.MapTo<Verisoft.EntityLibrary.Model.Currency, CurrencyEditModel>();
        }

        public static Verisoft.EntityLibrary.Model.Currency ToEntity(this CurrencyEditModel model)
        {
            var currency = model.MapTo<CurrencyEditModel, Verisoft.EntityLibrary.Model.Currency>();
            currency.Insertdate = DateTime.Now;
            currency.InsertuserId = UserProfile.Current.UserID;
            return currency;
        }

        public static Verisoft.EntityLibrary.Model.Currency ToEntity(this CurrencyEditModel model, Verisoft.EntityLibrary.Model.Currency destination)
        {
            var currency = model.MapTo(destination);
            currency.Lastupdatedate = DateTime.Now;
            currency.LastupdateuserId = UserProfile.Current.UserID;
            return currency;
        }
    }
}