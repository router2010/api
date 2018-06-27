using CommonTypes.Page;
using System.Linq;
using Verisoft.EntityLibrary;
using Verisoft.Modules.Services.MerchantProduct.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.MerchantProduct.Atom
{
    public class MerchantProductService : GenericRepository<EntityLibrary.Model.MerchantProduct>, IMerchantProductRepository
    {
        public MerchantProductService(TmsContext dbContextFactory) : base(dbContextFactory)
        {

        }

        public PagedList<MerchantProductModel> GetAllMerchantCategory(int pageIndex = 0, int pageSize = int.MaxValue, int merchantId = 0)
        {
            var query = (from merchantProduct in Context.MerchantProduct
                         join category in Context.Category on merchantProduct.CategoryId equals category.CategoryId
                         where merchantProduct.MerchantId == merchantId
                         select new MerchantProductModel
                         {
                             CategoryId = category.CategoryId,
                             Name  = category.Name,
                             Displayorder = category.Displayorder,
                             Picture = category.Picture
                         }).OrderByDescending(r => r.CategoryId);

            return new PagedList<MerchantProductModel>(query, pageIndex, pageSize);
        }
    }
}
