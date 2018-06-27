using CommonTypes.Page;
using System;
using Verisoft.Modules.Services.MerchantProduct.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.MerchantProduct
{
    public interface IMerchantProductRepository : IGenericRepository<EntityLibrary.Model.MerchantProduct>
    {
       PagedList<MerchantProductModel> GetAllMerchantCategory(int merchantId = 0, int categoryId = 0, int displayOrder = 0, int pageIndex = 0, string name = null, string picture = null, int pageSize = int.MaxValue);
    }
}
