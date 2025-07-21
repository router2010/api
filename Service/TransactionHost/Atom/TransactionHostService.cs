using System.Collections.Generic;
using System.Linq;
using Verisoft.EntityLibrary;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.TransactionHost.Atom
{
    public class TransactionHostService: GenericRepository<Verisoft.EntityLibrary.Model.TransactionHost>, ITransactionHostRepository
    {
        public TransactionHostService(TmsContext stockTrackingEntities) : base(stockTrackingEntities)
        {

        }

        public IList<Verisoft.EntityLibrary.Model.TransactionHost> GetTransactionHosts()
        {
            return Context.TransactionHost.OrderByDescending(th => th.ID).ToList();
        }
    }
}
