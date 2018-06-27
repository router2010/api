using CommonTypes.Page;
using System;
using Verisoft.Modules.Services.MerchantProduct.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.MerchantProduct
{
    public interface IMerchantProductRepository : IGenericRepository<EntityLibrary.Model.MerchantProduct>
    {
       PagedList<MerchantProductModel> GetAllMerchantCategory(int merchantId, int pageIndex = 0, int pageSize = Int32.MaxValue);
    }
}
