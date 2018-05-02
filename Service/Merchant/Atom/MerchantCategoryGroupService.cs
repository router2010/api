using Verisoft.EntityLibrary;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Merchant.Atom
{
    public class MerchantCategoryGroupService : GenericRepository<MerchantCategoryGroup>, IMerchantCategoryGroupRepository
    {
        public MerchantCategoryGroupService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {

        } 
    }
}