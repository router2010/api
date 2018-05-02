using CommonTypes.Page;
using Verisoft.Modules.Services.Merchant.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Merchant
{
    public interface IMerchantRepository : IGenericRepository<Verisoft.EntityLibrary.Model.Merchant>
    {
        IPagedList<MerchantDisplayModel> GetAllMerchantDisplayModel(int pageIndex = 0, int pageSize = int.MaxValue, string merchantCode = null, string name = null,
            string dba = null, int? mcg = null, string mcc = null, int? status = null);
        MerchantModel GetMerchantModelByMerchantId(int merchantId);
    }
}