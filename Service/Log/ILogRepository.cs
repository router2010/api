using CommonTypes.Page;
using System;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Log
{
    public interface ILogRepository : IGenericRepository<NlogHistory>
    {
        IPagedList<NlogHistory> GetAllLog(int pageIndex = 0, int pageSize = Int32.MaxValue, string message = null, string level = null);
    }
}
