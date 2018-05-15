using Verisoft.EntityLibrary;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Merchant.Atom
{
    public class MerchantCategoryCodeService : GenericRepository<MerchantCategoryCode>, IMerchantCategoryCodeRepository
    {
        public MerchantCategoryCodeService(TmsContext stockTrackingEntities) : base(stockTrackingEntities)
        {

        } 
    }
}