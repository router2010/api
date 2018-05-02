using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TmsWebAPI.Extensions.Constant;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.Applications.BackOffice.Models.Constant;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class ConstantController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public ConstantController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Constant(DataSourceRequest command, ConstantSearchModel model)
        {
            var constants = _unitOfWork.ConstantRepository.GetAllConstant(
                pageIndex: command.Page - 1,
                pageSize: command.PageSize,
                constantName: model.CONSTANT_NAME,
                constantDisplay: model.CONSTANT_DISPLAY,
                status: model.STATUS);

            return Ok(constants.ToGridModel());
        }


        [HttpGet("{id:int}")]
        public IActionResult Constant(int id)
        {
            var constant = _unitOfWork.ConstantRepository.FindFirstBy(r => r.ConstantId == id);
            if (constant == null)
                return BadRequest();

            return Ok(constant);
        }


        [HttpPost]
        public IActionResult Create([FromBody] ConstantEditModel model)
        {
            if (ModelState.IsValid)
            {
                var constant = model.ToEntity();
                _unitOfWork.Repository<Verisoft.EntityLibrary.Model.Constant>().Add(constant);

                var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
                if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
                {
                    return Constant(constant.ConstantId);
                }
            }
            return BadRequest(model);
        }


        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] ConstantEditModel model)
        {

            var constantEdit = _unitOfWork.Repository<Verisoft.EntityLibrary.Model.Constant>().FindFirstBy(r => r.ConstantId == model.CONSTANT_ID);
            if (constantEdit == null)
                return BadRequest();

            var constant = model.ToEntity(constantEdit);
            _unitOfWork.Repository<Verisoft.EntityLibrary.Model.Constant>().Edit(model.ToEntity(constant));

            var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
            if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
            {
                return Constant(constant.ConstantId);
            }
            return BadRequest(model);



        }
    }
}