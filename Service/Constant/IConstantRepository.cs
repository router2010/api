using CommonTypes.Page;
using Verisoft.EntityLibrary;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Constant
{
    public interface IConstantRepository : IGenericRepository<Verisoft.EntityLibrary.Model.Constant>
    {
        IPagedList<Verisoft.EntityLibrary.Model.Constant> GetAllConstant(int pageIndex = 0, int pageSize = int.MaxValue, string constantName = null, string constantDisplay = null, int? status = null);
    }
}