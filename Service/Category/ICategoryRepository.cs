using CommonTypes.Page;
using System;
using Verisoft.Modules.Services.Category.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Category
{
    public interface ICategoryRepository : IGenericRepository<EntityLibrary.Model.Category>
    {
        PagedList<CategoryModel> GetAllCategory(int pageIndex = 0, int pageSize = Int32.MaxValue, string name = null, int? status = null, string terminalCode = null);
    }
}
