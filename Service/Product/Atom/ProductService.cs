using CommonTypes.Page;
using Verisoft.EntityLibrary;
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
    }
}
