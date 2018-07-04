using System;
using System.Linq;
using CommonTypes.Page;
using Verisoft.EntityLibrary;
using Verisoft.Modules.Services.Category.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Category.Atom
{
    public class CategoryService : GenericRepository<Verisoft.EntityLibrary.Model.Category>, ICategoryRepository
    {
        public CategoryService(TmsContext dbContextFactory) : base(dbContextFactory)
        {

        }

        public PagedList<CategoryModel> GetAllCategory(int pageIndex = 0, int pageSize = int.MaxValue, string name = null, int? status = null, string terminalCode = null)
        {
            var query = (from merchantProduct in Context.MerchantProduct
                         join category in Context.Category on merchantProduct.CategoryId equals category.CategoryId
                         join terminal in Context.Terminal on merchantProduct.MerchantId equals terminal.MerchantId
                         where
                             (string.IsNullOrEmpty(name) || category.Name.Contains(name)) &&
                             (!status.HasValue || category.Status == status) &&
                             terminal.TerminalCode == terminalCode &&
                             category.Product.Count > 0
                         group category by category into category
                         select new CategoryModel
                         {
                             CategoryId = category.Key.CategoryId,
                             Name = category.Key.Name,
                             Displayorder = category.Key.Displayorder,
                             Picture = category.Key.Picture,
                         }).OrderByDescending(r => r.CategoryId);

            return new PagedList<CategoryModel>(query, pageIndex, pageSize);
        }
    }
}
