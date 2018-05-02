using CommonTypes.Page;
using System;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.TerminalAcquirer
{
    public interface ITerminalAcquirerRepository : IGenericRepository<TerminalAcquirerMap>
    {
        IPagedList<TerminalAcquirerMap> GetAllTerminalAcquirer(int pageIndex = 0, int pageSize = Int32.MaxValue, int terminalId = 0);
    }
}