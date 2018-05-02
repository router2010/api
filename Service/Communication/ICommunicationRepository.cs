using CommonTypes.Page;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Communication
{
    public interface ICommunicationRepository : IGenericRepository<EntityLibrary.Model.Communication>
    {
        IPagedList<EntityLibrary.Model.Communication> GetAllCommunication(int pageIndex = 0, int pageSize = int.MaxValue, string name = null, int? status = null);
    }
}