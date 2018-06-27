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

        public PagedList<MerchantProductModel> GetAllMerchantCategory(int merchantId=0, int categoryId=0, int displayOrder = 0, int pageIndex = 0, string name=null, string picture = null,int pageSize = int.MaxValue)
        {
            var query = (from merchantProduct in Context.MerchantProduct
                         join category in Context.Category on merchantProduct.CategoryId equals category.CategoryId
                         where merchantProduct.MerchantId == merchantId
                         select new MerchantProductModel
                         {
                             MerchantId= merchantProduct.MerchantId,
                             CategoryId = category.CategoryId,
                             Name = category.Name,
                             Displayorder = category.Displayorder,
                             Picture = category.Picture
                         }).OrderByDescending(r => r.CategoryId);

            return new PagedList<MerchantProductModel>(query, pageIndex, pageSize);
        }
    }
}
