using CommonTypes.Page;
using Verisoft.EntityLibrary;
using System;
using System.Linq;
using Verisoft.Modules.Services.Repository;
using Verisoft.EntityLibrary.Model;

namespace Verisoft.Modules.Services.CAPublicKeys.Atom
{
    public class CAPublicKeyService : GenericRepository<CaPublicKeys>, ICAPublicKeyRepository
    {
        public CAPublicKeyService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {

        }

        public IPagedList<CaPublicKeys> GetAllCAPublicKey(int pageIndex = 0, int pageSize = Int32.MaxValue, string name = null, string rid = null, string index = null, string exponent = null, int? status = null)
        {
            var query = (from acquirer in Context.CaPublicKeys
                         where
                             (string.IsNullOrEmpty(name) || acquirer.Name.Contains(name)) &&
                             (string.IsNullOrEmpty(rid) || acquirer.CapkRid == rid) &&
                             (string.IsNullOrEmpty(index) || acquirer.CapkRid == index) &&
                             (string.IsNullOrEmpty(exponent) || acquirer.CapkRid == exponent) &&
                             (!status.HasValue || acquirer.Status == status)
                         select acquirer).OrderByDescending(r => r.CaPublicKeysId);

            return new PagedList<CaPublicKeys>(query, pageIndex, pageSize);
        }
    }
}