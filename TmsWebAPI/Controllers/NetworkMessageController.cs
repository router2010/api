using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.Applications.BackOffice.Models.NetworkMessage;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class NetworkMessageController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public NetworkMessageController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult NetworkMessage(DataSourceRequest command, NetworkMessageSearchModel model)
        {
            var networkMessagess = _unitOfWork.NetworkMessageRespository.GetAllNetworkMessagess(
                pageIndex: command.Page - 1,
                pageSize: command.PageSize,
                mti: model.MTI,
                processingCode: model.PROCESSING_CODE,
                stan: model.STAN,
                retRefNo: model.RET_REFNO,
                terminalSerialNo: model.TERMINAL_SERIALNO,
                terminalCode: model.TERMINAL_CODE,
                responseCode: model.RESPONSE_CODE);

            return Ok(networkMessagess);          
        }


        [HttpGet("{id:int}")]
        public IActionResult NetworkMessage(int id)
        {
            var networkmessage = _unitOfWork.NetworkMessageRespository.FindFirstBy(r => r.NetworkMessagesId == id);
            if (networkmessage == null)
                return BadRequest();

            return Ok(networkmessage);
        }
    }
}