using CommonTypes.Page;
using System;
using System.Linq;
using Verisoft.EntityLibrary;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.BIN_.Atom
{
    public class BinService : GenericRepository<Bin>, IBinRepository
    {
        public BinService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {

        } 

        public IPagedList<Bin> GetAllBin(int pageIndex = 0, int pageSize = Int32.MaxValue, int? issuerId = null, int? acquirerId = null, int? brandId = null,
            int? sharedBrandId = null, int? cardTypeId = null, string name = null, string binNumber = null, int? status = null)
        {
            var query = (from bin in Context.Bin
                         where
                             (!issuerId.HasValue || bin.IssuerId == issuerId) &&
                             (!acquirerId.HasValue || bin.AcquirerId == acquirerId) &&
                             (!brandId.HasValue || bin.BrandId == brandId) &&
                             (!sharedBrandId.HasValue || bin.SharedBrandId == sharedBrandId) &&
                             (!cardTypeId.HasValue || bin.CardTypeId == cardTypeId) &&
                             (string.IsNullOrEmpty(name) || bin.Name.Contains(name)) &&
                             (string.IsNullOrEmpty(binNumber) || bin.BinNumber == binNumber) &&
                             (!status.HasValue || bin.Status == status)
                         select bin).OrderByDescending(r => r.BinId);

            return new PagedList<Bin>(query, pageIndex, pageSize);
        }
    }
}