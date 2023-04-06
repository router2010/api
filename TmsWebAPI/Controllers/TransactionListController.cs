using CommonTypes;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TmsWebAPI.Infrastructure;
using TmsWebAPI.Infrastructure.TLV;
using TmsWebAPI.Models.Transaction;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    public class TransactionListController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public TransactionListController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        [HttpPost]
        public IActionResult GetTransactionList([FromBody] TransactionModel model)
        {
            if (model == null)
                return BadRequest("model is null");

            var claimTerminalCode = User.Claims.FirstOrDefault(r => r.Type == CustomClaimTypes.TerminalCode);
            if (claimTerminalCode == null)
                return BadRequest("Terminal Code claim doesn't exist in the token");

            var claimDeviceType = User.Claims.FirstOrDefault(r => r.Type == CustomClaimTypes.DeviceType);
            if (claimDeviceType == null)
                return BadRequest("Terminal device type claim doesn't exist in the token");

            var claimTerminalDeviceId = User.Claims.Where(r => r.Type == CustomClaimTypes.DeviceId).FirstOrDefault();
            if (claimTerminalDeviceId == null)
                return BadRequest("Terminal device id claim doesn't exist in the token");

            var terminalDevice = _unitOfWork.Repository<TerminalDevice>().FindFirstBy(r => r.TerminalDeviceId == int.Parse(claimTerminalDeviceId.Value));

            if (terminalDevice == null)
                return NotFound("Terminal Device not found"); //return NoContent();

            else if (terminalDevice.Status != (int)Enums.Flag.ACTIVE)
                return NotFound("Terminal Device is not active");

            var terminal = _unitOfWork.TerminalRepository.FindFirstBy(r => r.TerminalCode == claimTerminalCode.Value && r.TerminalId == terminalDevice.TerminalId);

            if (terminal == null)
                return NotFound("Terminal not found");

            if (terminal.Status != (int)Enums.Flag.ACTIVE)
                return NotFound("Terminal is not active");



            if (!string.IsNullOrEmpty(model.DataField63))
            {
                TLV tlv = new TLV();
                tlv.ParseTlv(Utils.HexToByteArray(model.DataField63));

                if(tlv!=null && tlv?.getFirstObject("24")?.Value !=null)
                {
                    var batchTrackIdByte = tlv.getFirstObject("24").Value;
                    var batchTrackIdString = Encode.ByteArrayToString(batchTrackIdByte);
                    var transactionListByTrackId = _unitOfWork.IsoMessageRepository.GetTransactionListByBatchTrackId(batchTrackIdString, terminal.TerminalCode, terminal.SerialNo);
                    
                    if (transactionListByTrackId.Count>0)
                    {
                        return Ok(transactionListByTrackId);
                    }
                    return NotFound("Not Found (IsoMessageDetail does not exist.)");
                }
                return NotFound("Not Found (BatchTrachId does not exist.)");
            }
            return NotFound("Not Found (DataField63 is null)");
        } 
    }
}
