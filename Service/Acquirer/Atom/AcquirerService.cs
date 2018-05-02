using CommonTypes.Page;
using System;
using System.Collections.Generic;
using System.Linq;
using Verisoft.EntityLibrary;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Acquirer.Atom
{
    public class AcquirerService : GenericRepository<EntityLibrary.Model.Acquirer>, IAcquirerRepository
    {
        public AcquirerService(StockTrackingEntities dbContextFactory) : base(dbContextFactory)
        {

        } 

        public PagedList<EntityLibrary.Model.Acquirer> GetAllAcquirer(int pageIndex = 0, int pageSize = Int32.MaxValue, string name = null, string displayName = null, string shortName = null,
            string acquirerCode = null, int? status = null)
        {
            var query = (from acquirer in Context.Acquirer
                         where
                             (string.IsNullOrEmpty(name) || acquirer.Name.Contains(name)) &&
                             (string.IsNullOrEmpty(displayName) || acquirer.DisplayName.Contains(displayName)) &&
                             (string.IsNullOrEmpty(shortName) || acquirer.ShortName.Contains(shortName)) &&
                             (string.IsNullOrEmpty(acquirerCode) || acquirer.AcquirerCode == acquirerCode) &&
                             (!status.HasValue || acquirer.Status == status)
                         select acquirer).OrderByDescending(r => r.AcquirerId);

            return new PagedList<EntityLibrary.Model.Acquirer>(query, pageIndex, pageSize);
        }

        public IList<EntityLibrary.Model.Acquirer> GetAcquirerNotInTerminalAcquirerMapByTerminalId(int terminalId, int terminalAcquirerMapId = 0)
        {
            return (from acquirer in Context.Acquirer
                    let terminalAcquirerMaps = (from terminalAcquirerMap in Context.TerminalAcquirerMap
                                                where terminalAcquirerMap.TerminalId == terminalId &&
                                                      (terminalAcquirerMapId == 0 || terminalAcquirerMap.TerminalAcquirerMapId != terminalAcquirerMapId)
                                                select terminalAcquirerMap)
                    where !terminalAcquirerMaps.Any(r => r.AcquirerId == acquirer.AcquirerId)
                    select acquirer).ToList();
        }

        public IList<EntityLibrary.Model.Acquirer> GetAcquirerInTerminalAcquirerMapByTerminalId(int terminalId)
        {
            return (from terminalAcquirerMap in Context.TerminalAcquirerMap
                    join acquirer in Context.Acquirer on terminalAcquirerMap.AcquirerId equals acquirer.AcquirerId
                    where terminalAcquirerMap.TerminalId == terminalId
                    group new { acquirer } by new { acquirer } into ac
                    select ac.Key.acquirer).ToList();
        }
    }
}