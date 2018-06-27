using Microsoft.AspNetCore.Mvc;
using TmsWebAPI.Extensions.MerchantProduct;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.MerchantProduct.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    //[Authorize]
    public class MerchantProductController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public MerchantProductController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult MerchantProduct(DataSourceRequest command, MerchantProductModel model)
        {
            var merchantproducts = _unitOfWork.MerchantProductRepository.GetAllMerchantCategory(
                pageIndex: command.Page - 1,
                pageSize: command.PageSize,
                categoryId: model.CategoryId,
                merchantId: model.MerchantId,
                name: model.Name,
                picture: model.Picture,
                displayOrder: model.Displayorder);

            return Ok(merchantproducts);

            // return Ok(merchantproducts.ToList());
            // return Ok(merchantproducts.ToGridModel());

        }

        [HttpGet("{id:int}")]
        public IActionResult MerchantProduct(int id)
        {
            var merchantproduct = _unitOfWork.MerchantProductRepository.FindFirstBy(r => r.MerchantId == id);
            if (merchantproduct == null)
                return BadRequest();

            return Ok(merchantproduct);
        }


        [HttpPost]
        public IActionResult Create([FromBody] MerchantProductModel model)
        {
            if (ModelState.IsValid)
            {
                var merchantproduct = model.ToEntity();
                _unitOfWork.Repository<MerchantProduct>().Add(merchantproduct);

                var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
                if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
                {
                    return MerchantProduct(merchantproduct.MerchantId);
                }
                //ErrorNotification(servicePrimitiveResponse.InnerException.Message);
            }
            return BadRequest(model);
        }


        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] MerchantProductModel model)
        {
            var merchantproductEdit = _unitOfWork.Repository<MerchantProduct>().FindFirstBy(r => r.MerchantId == id);
            if (merchantproductEdit == null)
                return BadRequest();

            var merchantproduct = model.ToEntity(merchantproductEdit);
            _unitOfWork.Repository<MerchantProduct>().Edit(merchantproduct);

            var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
            if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
            {
                return MerchantProduct(merchantproduct.MerchantId);
            }

            return BadRequest(model);
        }



    }
}