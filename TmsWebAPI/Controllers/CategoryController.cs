using Microsoft.AspNetCore.Mvc;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    //[Authorize]
    public class CategoryController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public CategoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Category(DataSourceRequest command, string terminalCode)
        {
            var categories = _unitOfWork.CategoryRepository.GetAllCategory(
                pageIndex: command.Page - 1,
                pageSize: command.PageSize,
                terminalCode: terminalCode);

            return Ok(categories);
        }
    }
}