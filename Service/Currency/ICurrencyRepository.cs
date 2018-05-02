using CommonTypes.Page;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Currency
{
    public interface ICurrencyRepository : IGenericRepository<Verisoft.EntityLibrary.Model.Currency>
    {
        IPagedList<Verisoft.EntityLibrary.Model.Currency> GetAllCurrency(int pageIndex = 0, int pageSize = int.MaxValue, string name = null, string alphebeticCode = null, string numericCode = null, int? status = null);
    }
}