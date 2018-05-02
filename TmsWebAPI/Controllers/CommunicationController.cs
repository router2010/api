using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TmsWebAPI.Extensions.Communication;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.Applications.BackOffice.Models.Communication;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class CommunicationController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public CommunicationController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public virtual IActionResult Communication(DataSourceRequest command, CommunicationSearchModel model)
        {
            var communications = _unitOfWork.CommunicationRepository.GetAllCommunication(
                pageIndex: command.Page - 1,
                pageSize: command.PageSize,
                name: model.NAME,
                status: model.STATUS);

            return Ok(communications);
        }

        [HttpGet("{id:int}")]
        public IActionResult Communication(int id)
        {
            var communication = _unitOfWork.CommunicationRepository.FindFirstBy(r => r.CommunicationId == id);
            if (communication == null)
                return BadRequest();

            return Ok(communication);
        }


        [HttpPost]
        public IActionResult Create(CommunicationEditModel model)
        {
            if (ModelState.IsValid)
            {
                var communication = model.ToEntity();
                _unitOfWork.Repository<Communication>().Add(communication);
                var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
                if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
                {
                    return Communication(communication.CommunicationId);
                }

            }
            return BadRequest(model);
        }


        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] CommunicationEditModel model)
        {
            var communicationEdit = _unitOfWork.Repository<Communication>().FindFirstBy(r => r.CommunicationId == model.COMMUNICATION_ID);
            if (communicationEdit == null)
                return BadRequest();

            var communication = model.ToEntity(communicationEdit);
            _unitOfWork.Repository<Communication>().Edit(model.ToEntity(communicationEdit));

            var servicePrimitiveResponse = _unitOfWork.Commit(UserProfile.Current.UserID);
            if (servicePrimitiveResponse.ResponseCode == ResponseCode.SUCCESSFUL)
            {
                return Communication(communication.CommunicationId);
            }

            return BadRequest(model);
        }

    }
}