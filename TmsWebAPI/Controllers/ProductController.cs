using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.Modules.Services.Product.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    public class ProductController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Product(DataSourceRequest command, int categoryId, string terminalCode)
        {
            var products = _unitOfWork.ProductRepository.GetAllProductModel(
                pageIndex: command.Page - 1,
                pageSize: command.PageSize,
                categoryId: categoryId,
                terminalCode: terminalCode
                );

            if (products.Any())
            {
                foreach (var item in products)
                {
                    item.picture = string.Format($"http://cardixtms.verisoft.com/Content/Files/Images/" + item.picture);
                }
            }

            return Ok(products);
        }

    }
}