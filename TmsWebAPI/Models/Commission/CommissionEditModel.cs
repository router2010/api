using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.Applications.BackOffice.Models.Commission
{
    public class CommissionEditModel
    {
        public CommissionEditModel()
        {
            Brands = new List<BrandEditModel>();
        }
        public IList<BrandEditModel> Brands { get; set; }
    }

    public class BrandEditModel
    {
        public BrandEditModel()
        {
            ProductTypes = new List<ProductTypeEditModel>();
        }

        public int BRAND_ID { get; set; }

        public string BRAND_NAME { get; set; }

        [UIHint("DecimalNullable")]
        public decimal? THRESHOLD { get; set; }

        public IList<ProductTypeEditModel> ProductTypes { get; set; }
    }

    public class ProductTypeEditModel
    {
        public int? COMMISSION_ID { get; set; }

        public int PRODUCT_TYPE_ID { get; set; }

        public string PRODUCT_TYPE_NAME { get; set; }

        [UIHint("DecimalNullable")]
        public decimal? COMMISSION_RATE { get; set; }
    }
}