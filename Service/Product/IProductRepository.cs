using CommonTypes.Page;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Product
{
    public interface IProductRepository: IGenericRepository<EntityLibrary.Model.Product>
    {
        PagedList<EntityLibrary.Model.Product> GetAllProduct(int pageIndex = 0, int pageSize = int.MaxValue, int? categoryId = null, string shortName = null, string name = null,
            string productCode = null, string upc = null, decimal? taxRate = null, decimal? calorie = null, int? status = null);

        PagedList<Model.ProductModel> GetAllProductModel(int pageIndex = 0, int pageSize = int.MaxValue, int categoryId=0, string terminalCode = null);
    }
}
