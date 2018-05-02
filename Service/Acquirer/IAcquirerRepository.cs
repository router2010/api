using System;
using System.Collections.Generic;
using Verisoft.Modules.Services.Repository;
using CommonTypes.Page; 

namespace Verisoft.Modules.Services
{
    public interface IAcquirerRepository : IGenericRepository<Verisoft.EntityLibrary.Model.Acquirer>
    {
        PagedList<Verisoft.EntityLibrary.Model.Acquirer> GetAllAcquirer(int pageIndex = 0, int pageSize = Int32.MaxValue, string name = null, string displayName = null, string shortName = null, string acquirerCode = null, int? status = null);

        IList<Verisoft.EntityLibrary.Model.Acquirer> GetAcquirerNotInTerminalAcquirerMapByTerminalId(int terminalId, int terminalAcquirerMapId = 0);

        IList<Verisoft.EntityLibrary.Model.Acquirer> GetAcquirerInTerminalAcquirerMapByTerminalId(int terminalId);
    }
}