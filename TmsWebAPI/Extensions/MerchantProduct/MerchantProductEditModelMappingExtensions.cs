using CommonTypes.Page;
using System;
using System.Collections.Generic;
using Verisoft.Applications.BackOffice.Extensions;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.Modules.Services.MerchantProduct.Model;

namespace TmsWebAPI.Extensions.MerchantProduct
{
    public static class MerchantProductEditModelMappingExtensions
    {
        public static IEnumerable<MerchantProductModel> ToGridModel(this IPagedList<Verisoft.EntityLibrary.Model.MerchantProduct> entity)
        {
            return entity.MapTo<IEnumerable<Verisoft.EntityLibrary.Model.MerchantProduct>, IEnumerable<MerchantProductModel>>();
        }

        public static MerchantProductModel ToModel(this Verisoft.EntityLibrary.Model.MerchantProduct entity)
        {
            return entity.MapTo<Verisoft.EntityLibrary.Model.MerchantProduct, MerchantProductModel>();
        }

        public static Verisoft.EntityLibrary.Model.MerchantProduct ToEntity(this MerchantProductModel model)
        {
            var merchantproduct = model.MapTo<MerchantProductModel, Verisoft.EntityLibrary.Model.MerchantProduct>();
            merchantproduct.Insertdate = DateTime.Now;
            merchantproduct.InsertuserId = UserProfile.Current.UserID;
            return merchantproduct;
        }

        public static Verisoft.EntityLibrary.Model.MerchantProduct ToEntity(this MerchantProductModel model, Verisoft.EntityLibrary.Model.MerchantProduct destination)
        {
            var merchantproduct = model.MapTo(destination);
            merchantproduct.Lastupdatedate = DateTime.Now;
            merchantproduct.LastupdateuserId = UserProfile.Current.UserID;
            return merchantproduct;
        }
    }
}
