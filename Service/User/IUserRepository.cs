using CommonTypes.Page;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.User
{
    public interface IUserRepository : IGenericRepository<Verisoft.EntityLibrary.Model.User>
    {
        IPagedList<Verisoft.EntityLibrary.Model.User> GetAllUser(int pageIndex = 0, int pageSize = int.MaxValue, string name = null,
            string surname = null, string username = null, string email = null, int? userTypeId = null, int? status = null);
    }
}