using CommonTypes.Page;
using Verisoft.EntityLibrary;
using System;
using System.Linq;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.TerminalAcquirer.Atom
{
    public class TerminalAcquirerService : GenericRepository<TerminalAcquirerMap>, ITerminalAcquirerRepository
    {
        public TerminalAcquirerService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {

        } 

        public IPagedList<TerminalAcquirerMap> GetAllTerminalAcquirer(int pageIndex = 0, int pageSize = Int32.MaxValue, int terminalId = 0)
        {
            var query = (from terminalAcquirer in Context.TerminalAcquirerMap
                         where terminalAcquirer.TerminalId == terminalId
                         select terminalAcquirer).OrderByDescending(r => r.TerminalAcquirerMapId);

            return new PagedList<TerminalAcquirerMap>(query, pageIndex, pageSize);
        }
    }
}