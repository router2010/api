using CommonTypes.Page;

using System;
using System.Linq;
using Verisoft.EntityLibrary;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Currency.Atom
{
    public class CurrencyService : GenericRepository<Verisoft.EntityLibrary.Model.Currency>, ICurrencyRepository
    {
        public CurrencyService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {

        }

        public IPagedList<Verisoft.EntityLibrary.Model.Currency> GetAllCurrency(int pageIndex = 0, int pageSize = Int32.MaxValue, string name = null, string alphebeticCode = null, string numericCode = null, int? status = null)
        {
            var query = (from constant in Context.Currency
                         where
                             (string.IsNullOrEmpty(name) || constant.Name.Contains(name)) &&
                             (string.IsNullOrEmpty(alphebeticCode) || constant.Alphabeticcode.Contains(alphebeticCode)) &&
                             (string.IsNullOrEmpty(numericCode) || constant.Numericcode.Contains(numericCode)) &&
                             (!status.HasValue || constant.Status == status)
                         select constant).OrderByDescending(r => r.CurrencyId);

            return new PagedList<Verisoft.EntityLibrary.Model.Currency>(query, pageIndex, pageSize);
        }
    }
}