using CommonTypes;
using CommonTypes.Page;
using System.Linq;
using Verisoft.EntityLibrary;
using Verisoft.Modules.Services.Merchant.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Merchant.Atom
{
    public class MerchantService : GenericRepository<Verisoft.EntityLibrary.Model.Merchant>, IMerchantRepository
    {
        public MerchantService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {

        } 

        public IPagedList<MerchantDisplayModel> GetAllMerchantDisplayModel(int pageIndex = 0, int pageSize = int.MaxValue, string merchantCode = null, string name = null, string dba = null, int? mcg = null, string mcc = null, int? status = null)
        {
            var query = (from merchant in Context.Merchant
                         join categoryCode in Context.MerchantCategoryCode on merchant.Mcc equals categoryCode.Categorycode
                         where
                         (string.IsNullOrEmpty(merchantCode) || merchant.MerchantCode == merchantCode) &&
                         (string.IsNullOrEmpty(name) || merchant.Name.Contains(name)) &&
                         (string.IsNullOrEmpty(dba) || merchant.Dba.Contains(dba)) &&
                         (string.IsNullOrEmpty(mcc) || merchant.Mcc == mcc) &&
                         (!mcg.HasValue || merchant.Mcg == mcg) &&
                         (!status.HasValue || merchant.Status == status)
                         select new MerchantDisplayModel
                         {
                             MERCHANT_ID = merchant.MerchantId,
                             MERCHANT_CODE = merchant.MerchantCode,
                             NAME = merchant.Name,
                             DBA = merchant.Dba,
                             MERCHANT_CATEGORY_CODE = categoryCode.Categorycode,
                             MERCHANT_CATEGORY_NAME = categoryCode.Name,
                             STATUS = merchant.StatusNavigation.ConstantDisplay
                         }).OrderByDescending(r => r.MERCHANT_ID);

            return new PagedList<MerchantDisplayModel>(query, pageIndex, pageSize);
        }

        public MerchantModel GetMerchantModelByMerchantId(int merchantId)
        {
            return (from merchant in Context.Merchant
                    join contactinfo in Context.Contactinfo on merchant.MerchantId equals contactinfo.ObjectId into c
                    from contactinfo in c.DefaultIfEmpty().Where(r => r.ObjecttypeId == (int)Enums.ObjectType.Merchant)
                    where merchant.MerchantId == merchantId
                    select new MerchantModel
                    {
                        Merchant = merchant,
                        ContactInfo = contactinfo
                    }).FirstOrDefault();
        }
    }
}