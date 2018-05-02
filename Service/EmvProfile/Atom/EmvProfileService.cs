using CommonTypes.Page;
using Verisoft.EntityLibrary;
using System;
using System.Linq;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.EmvProfile.Atom
{
    public class EmvProfileService : GenericRepository<Verisoft.EntityLibrary.Model.EmvProfile>, IEmvProfileRepository
    {
        public EmvProfileService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {
        }

        public IPagedList<Verisoft.EntityLibrary.Model.EmvProfile> GetAllEMVProfile(int pageIndex = 0, int pageSize = Int32.MaxValue, string name = null, int? status = null)
        {
            var query = (from emvProfile in Context.EmvProfile
                         where
                             (string.IsNullOrEmpty(name) || emvProfile.Name.Contains(name)) &&
                             (!status.HasValue || emvProfile.Status == status)
                         select emvProfile).OrderByDescending(r => r.EmvProfileId);

            return new PagedList<Verisoft.EntityLibrary.Model.EmvProfile>(query, pageIndex, pageSize);
        }
    }
}