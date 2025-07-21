using System.Collections.Generic;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.TransactionHost
{
    public interface ITransactionHostRepository : IGenericRepository<EntityLibrary.Model.TransactionHost>
    {
        IList<EntityLibrary.Model.TransactionHost> GetTransactionHosts();
    }
}
