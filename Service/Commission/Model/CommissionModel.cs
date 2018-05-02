using System.Collections.Generic;

namespace Verisoft.Modules.Services.Commission.Model
{
    public class CommissionModel
    {
        public IList<Brand> BrandList { get; set; }
    }

    public class Brand
    {
        public Brand()
        {
            ProductTypeList = new List<ProductType>();
        }

        public int BRAND_ID { get; set; }

        public string BRAND_NAME { get; set; }

        public decimal? THRESHOLD { get; set; }

        public List<ProductType> ProductTypeList { get; set; }
    }

    public class ProductType
    {
        public int? COMMISSION_ID { get; set; }

        public int PRODUCT_TYPE_ID { get; set; }

        public string PRODUCT_TYPE_NAME { get; set; }

        public decimal? COMMISSION_RATE { get; set; }
    }
}