using System;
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

        public PagedList<CategoryModel> GetAllCategory(int pageIndex = 0, int pageSize = int.MaxValue, string name = null, int? status = null)
        {
            throw new NotImplementedException();
        }
    }
}
