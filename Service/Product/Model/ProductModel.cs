namespace Verisoft.Modules.Services.Product.Model
{
    public class ProductModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductShortName { get; set; }
        public decimal Price { get; set; }
        public string Picture { get; set; }
    }
}
