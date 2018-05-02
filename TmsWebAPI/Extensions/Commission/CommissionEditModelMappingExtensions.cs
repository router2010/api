using CommonTypes;
using System;
using System.Linq;
using Verisoft.Applications.BackOffice.Models.Commission;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Extensions.Commission
{
    public static class CommissionEditModelMappingExtensions
    {
        public static CommissionEditModel PrepareCommissionEditModel(IUnitOfWork unitOfWork, Enums.ObjectType objectType, int objectId = 0)
        {
            var commissionModel = unitOfWork.CommissionRepository.GetCommissionModelByObjectTypeIdAndObjectId(objectType, objectId);
            if (commissionModel != null)
            {
                var model = new CommissionEditModel();
                foreach (var item in commissionModel.BrandList)
                {
                    var brand = new BrandEditModel
                    {
                        BRAND_ID = item.BRAND_ID,
                        BRAND_NAME = item.BRAND_NAME,
                        THRESHOLD = item.THRESHOLD.HasValue ? decimal.Round(item.THRESHOLD.Value, 2) : (decimal?)null
                    };

                    foreach (var productType in item.ProductTypeList)
                    {
                        var product = new ProductTypeEditModel
                        {
                            COMMISSION_ID = productType.COMMISSION_ID,
                            PRODUCT_TYPE_ID = productType.PRODUCT_TYPE_ID,
                            PRODUCT_TYPE_NAME = productType.PRODUCT_TYPE_NAME,
                            COMMISSION_RATE = productType.COMMISSION_RATE.HasValue ? decimal.Round(productType.COMMISSION_RATE.Value, 2) : (decimal?)null
                        };
                        brand.ProductTypes.Add(product);
                    }
                    model.Brands.Add(brand);
                }
                return model;
            }
            return null;
        }

        public static void AddCommissionToCommissionRepository(IUnitOfWork unitOfWork, CommissionEditModel commissionEditModel, Enums.ObjectType objectType, int objectId)
        {
            if (commissionEditModel != null && commissionEditModel.Brands.Count > 0)
            {
                foreach (var brand in commissionEditModel.Brands)
                {
                    var productTypeList = brand.ProductTypes.Where(r => r.COMMISSION_RATE.HasValue && r.COMMISSION_RATE.Value > 0);
                    foreach (var productType in productTypeList)
                    {
                        var commission = new Verisoft.EntityLibrary.Model.Commission
                        {
                            ObjecttypeId = (int)objectType,
                            ObjectId = objectId,
                            BrandId = brand.BRAND_ID,
                            ProductTypeId = productType.PRODUCT_TYPE_ID,
                            CommissionRate = productType.COMMISSION_RATE.GetValueOrDefault(),
                            Threshold = brand.THRESHOLD,
                            Insertdate = DateTime.Now,
                            InsertuserId = UserProfile.Current.UserID
                        };
                        unitOfWork.Repository<Verisoft.EntityLibrary.Model.Commission>().Add(commission);
                    }
                }
            }
        }

        public static void UpdateCommissionToCommissionRepository(IUnitOfWork unitOfWork, CommissionEditModel commissionEditModel, Verisoft.Modules.Services.Commission.Model.CommissionModel commissionModel, Enums.ObjectType objectType, int objectId)
        {
            if (commissionModel != null && commissionModel.BrandList.Count > 0)
            {
                foreach (var brand in commissionModel.BrandList)
                {
                    var temporaryBrand = commissionEditModel.Brands.FirstOrDefault(r => r.BRAND_ID == brand.BRAND_ID);
                    if (temporaryBrand != null)
                    {
                        foreach (var productType in brand.ProductTypeList)
                        {
                            var temporaryProductType = temporaryBrand.ProductTypes.FirstOrDefault(r => r.PRODUCT_TYPE_ID == productType.PRODUCT_TYPE_ID);
                            if (temporaryProductType != null &&
                               (productType.COMMISSION_RATE != temporaryProductType.COMMISSION_RATE ||
                                brand.THRESHOLD != temporaryBrand.THRESHOLD) &&
                                temporaryProductType.COMMISSION_ID.HasValue)
                            {
                                // Update
                                var commissionEdit = unitOfWork.Repository<Verisoft.EntityLibrary.Model.Commission>().FindFirstBy(r => r.CommissionId == temporaryProductType.COMMISSION_ID);
                                if (commissionEdit != null)
                                {
                                    var commission = commissionEdit;
                                    commission.CommissionRate = temporaryProductType.COMMISSION_RATE.GetValueOrDefault();
                                    commission.Threshold = temporaryBrand.THRESHOLD;
                                    commission.Lastupdatedate = DateTime.Now;
                                    commission.LastupdateuserId = UserProfile.Current.UserID;
                                    unitOfWork.Repository<Verisoft.EntityLibrary.Model.Commission>().Edit(commission);
                                }
                            }
                            else if (temporaryProductType != null && !temporaryProductType.COMMISSION_ID.HasValue && (temporaryProductType.COMMISSION_RATE.HasValue && temporaryProductType.COMMISSION_RATE > 0))
                            {
                                // Insert
                                var commission = new Verisoft.EntityLibrary.Model.Commission
                                {
                                    ObjecttypeId = (int)objectType,
                                    ObjectId = objectId,
                                    BrandId = temporaryBrand.BRAND_ID,
                                    ProductTypeId = temporaryProductType.PRODUCT_TYPE_ID,
                                    CommissionRate = temporaryProductType.COMMISSION_RATE.GetValueOrDefault(),
                                    Threshold = temporaryBrand.THRESHOLD,
                                    Insertdate = DateTime.Now,
                                    InsertuserId = UserProfile.Current.UserID
                                };
                                unitOfWork.Repository<Verisoft.EntityLibrary.Model.Commission>().Add(commission);
                            }
                            else
                            {
                                // There is no need to update same data again and again.
                            }
                        }
                    }
                }
            }
        }
    }
}