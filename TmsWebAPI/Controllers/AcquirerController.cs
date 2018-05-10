using Verisoft.Applications.BackOffice.Models;
using Verisoft.Applications.BackOffice.Models.Acquirer;
using Microsoft.AspNetCore.Mvc;
using Verisoft.Modules.Services.UnitOfWork;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using TmsWebAPI.Extensions.Acquirer;
using Microsoft.AspNetCore.Authorization;
using System.Linq;

namespace TmsWebAPI.Controllers
{
    [Authorize(Policy = "Member")]
    [Route("api/[controller]")]
    //[Authorize]
    public class AcquirerController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public AcquirerController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Acquirer(DataSourceRequest command, AcquirerSearchModel model)
        {
            //var user = User;
            //var username = user.Identity.Name;
            //var userId = int.Parse(user.Claims.FirstOrDefault(x => x.Type == "MembershipId").Value);

            var acquirers = _unitOfWork.AcquirerRepository.GetAllAcquirer(
                pageIndex: command.Page - 1,
                pageSize: command.PageSize,
                name: model.NAME,
                displayName: model.DISPLAY_NAME,
                shortName: model.SHORT_NAME,
                acquirerCode: model.ACQUIRER_CODE,
                status: model.STATUS);

            return Ok(acquirers.ToGridModel());
        }


        [HttpGet("{id:int}")]
        [ProducesResponseType(200, Type = typeof(Acquirer))]
        [ProducesResponseType(404)]
        public IActionResult Acquirer(int id)
        {
            var acquirer = _unitOfWork.AcquirerRepository.FindFirstBy(r => r.AcquirerId == id);
            if (acquirer == null)
                return BadRequest();
            
            return Ok(acquirer);
        }

        [HttpPost]
        [ProducesResponseType(201, Type = typeof(Acquirer))]
        [ProducesResponseType(400)]
        public IActionResult Create([FromBody] AcquirerEditModel model)
        {
            if (ModelState.IsValid)
            {
                var acquirer = model.ToEntity();
                _unitOfWork.Repository<Acquirer>().Add(acquirer);

                var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
                if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
                {
                    return Acquirer(acquirer.AcquirerId);
                }
                //ErrorNotification(servicePrimitiveResponse.InnerException.Message);
            }
            return BadRequest(model);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] AcquirerEditModel model)
        {
            var acquirerEdit = _unitOfWork.Repository<Acquirer>().FindFirstBy(r => r.AcquirerId == id);
            if (acquirerEdit == null)
                return BadRequest();

            var acquirer = model.ToEntity(acquirerEdit);
            _unitOfWork.Repository<Acquirer>().Edit(acquirer);

            var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
            if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
            {
                return Acquirer(acquirer.AcquirerId);
            }

            return BadRequest(model);
        }
    }
}