namespace Verisoft.Modules.Services.Product.Model
{
    public class ProductModel
    {
        public int categoryId { get; set; }
        public string categoryName { get; set; }
        public int productId { get; set; }
        public string productName { get; set; }
        public string productShortName { get; set; }
        public decimal price { get; set; }
        public string picture { get; set; }
    }
}
