using CommonTypes;
using Verisoft.EntityLibrary;
using System.Linq;
using Verisoft.Modules.Services.Commission.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Commission.Atom
{
    public class CommissionService : GenericRepository<Verisoft.EntityLibrary.Model.Commission>, ICommissionRepository
    {
        public CommissionService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {

        }
         
        public CommissionModel GetCommissionModelByObjectTypeIdAndObjectId(Enums.ObjectType objectType, int objectId)
        { 
            CommissionModel model = new CommissionModel
            {
                BrandList = (from brand in Context.Constant
                             where brand.ConstantName == CommonModules.CommonTypes.Constant.Brand
                                   && brand.Status == (int)Enums.Flag.ACTIVE
                             select new Brand
                             {
                                 BRAND_ID = brand.ConstantId,
                                 BRAND_NAME = brand.ConstantDisplay
                             }).ToList()
            };

            var productTypeList = (from productType in Context.Constant
                                   where productType.ConstantName == CommonModules.CommonTypes.Constant.ProductType
                                         && productType.Status == (int)Enums.Flag.ACTIVE
                                   select new ProductType
                                   {
                                       PRODUCT_TYPE_ID = productType.ConstantId,
                                       PRODUCT_TYPE_NAME = productType.ConstantDisplay
                                   }).ToList();

            if (objectId > 0)
            {
                var commissionTemporaryModelList = (from commission in Context.Commission
                                                    where commission.ObjecttypeId == (int)objectType &&
                                                          commission.ObjectId == objectId
                                                    select new
                                                    {
                                                        commission.CommissionId,
                                                        commission.ProductTypeId,
                                                        commission.BrandId,
                                                        commission.CommissionRate,
                                                        commission.Threshold
                                                    }).ToList();

                if (commissionTemporaryModelList.Any())
                {
                    foreach (Brand brand in model.BrandList)
                    {
                        foreach (ProductType productType in productTypeList)
                        {
                            var commissionTemporaryModel = (from commission in commissionTemporaryModelList
                                                            where commission.BrandId == brand.BRAND_ID &&
                                                                  commission.ProductTypeId == productType.PRODUCT_TYPE_ID
                                                            select new
                                                            {
                                                                commission.CommissionId,
                                                                commission.CommissionRate,
                                                                commission.Threshold
                                                            }).FirstOrDefault();

                            brand.ProductTypeList.Add(new ProductType
                            {
                                COMMISSION_ID = commissionTemporaryModel != null ? commissionTemporaryModel.CommissionId : (int?)null,
                                PRODUCT_TYPE_ID = productType.PRODUCT_TYPE_ID,
                                PRODUCT_TYPE_NAME = productType.PRODUCT_TYPE_NAME,
                                COMMISSION_RATE = commissionTemporaryModel != null ? commissionTemporaryModel.CommissionRate : (decimal?)null
                            });

                            if (commissionTemporaryModel != null && commissionTemporaryModel.Threshold.HasValue && commissionTemporaryModel.Threshold > 0)
                                brand.THRESHOLD = commissionTemporaryModel.Threshold;
                        }
                    }
                }
                else
                {
                    if (productTypeList.Any())
                    {
                        foreach (Brand brand in model.BrandList)
                        {
                            brand.ProductTypeList.AddRange(productTypeList);
                        }
                    }
                }
            }
            else
            {
                if (productTypeList.Any())
                {
                    foreach (Brand brand in model.BrandList)
                    {
                        brand.ProductTypeList.AddRange(productTypeList);
                    }
                }
            }

            return model;
        }
    }
}