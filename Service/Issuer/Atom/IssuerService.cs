using CommonTypes.Page;
using System;
using System.Linq;
using Verisoft.EntityLibrary;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Issuer.Atom
{
    public class IssuerService : GenericRepository<Verisoft.EntityLibrary.Model.Issuer>, IIssuerRepository
    {
        public IssuerService(TmsContext stockTrackingEntities) : base(stockTrackingEntities)
        {
            
        } 

        public IPagedList<Verisoft.EntityLibrary.Model.Issuer> GetAllIssuer(int pageIndex = 0, int pageSize = Int32.MaxValue, string name = null, string displayName = null, string shortName = null, string issuerCode = null, int? status = null)
        {
            var query = (from issuer in Context.Issuer
                         where
                             (string.IsNullOrEmpty(name) || issuer.Name.Contains(name)) &&
                             (string.IsNullOrEmpty(displayName) || issuer.DisplayName.Contains(displayName)) &&
                             (string.IsNullOrEmpty(shortName) || issuer.ShortName.Contains(shortName)) &&
                             (string.IsNullOrEmpty(issuerCode) || issuer.IssuerCode == issuerCode) &&
                             (!status.HasValue || issuer.Status == status)
                         select issuer).OrderByDescending(r => r.IssuerId);

            return new PagedList<Verisoft.EntityLibrary.Model.Issuer>(query, pageIndex, pageSize);
        }
    }
}