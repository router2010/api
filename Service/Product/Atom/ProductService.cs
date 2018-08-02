using System.Linq;
using CommonTypes.Page;
using Verisoft.EntityLibrary;
using Verisoft.Modules.Services.Product.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Product.Atom
{
    public class ProductService : GenericRepository<EntityLibrary.Model.Product>, IProductRepository
    {
        public ProductService(TmsContext dbContextFactory) : base(dbContextFactory)
        {

        }

        public PagedList<EntityLibrary.Model.Product> GetAllProduct(int pageIndex = 0, int pageSize = int.MaxValue, int? categoryId = null, string shortName = null, string name = null, string productCode = null, string upc = null, decimal? taxRate = null, decimal? calorie = null, int? status = null)
        {
            throw new System.NotImplementedException();
        }

        public PagedList<ProductModel> GetAllProductModel(int pageIndex = 0, int pageSize = int.MaxValue, int categoryId = 0, string terminalCode = null)
        {
            var query = (from merchantCategory in Context.MerchantProduct
                         join category in Context.Category on merchantCategory.CategoryId equals category.CategoryId
                         join product in Context.Product on merchantCategory.ProductId equals product.ProductId
                         join terminal in Context.Terminal on merchantCategory.MerchantId equals terminal.MerchantId
                         where merchantCategory.CategoryId == categoryId && terminal.TerminalCode == terminalCode
                         select new ProductModel
                         {
                             CategoryId = category.CategoryId,
                             CategoryName = category.Name,
                             ProductId = product.ProductId,
                             ProductName = product.Name,
                             ProductShortName = product.ShortName,
                             Price = merchantCategory.Price,
                             Picture = product.Picture,
                         }).OrderByDescending(r => r.CategoryId);

            return new PagedList<ProductModel>(query, pageIndex, pageSize);
        }
    }
}
