using CommonTypes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using TmsWebAPI.Models.Sms;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    public class SmsController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Log.ILogger _logger;
        public SmsController(IUnitOfWork unitOfWork, Log.ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        [HttpPost]
        //[ProducesResponseType(201, Type = typeof(SmsModel))]
        //[ProducesResponseType(400)]
        public IActionResult Create(string password, [FromBody] SmsModel model)
        {
            if (password != "Verisoft1881")
                return Unauthorized();

            var terminal = _unitOfWork.TerminalRepository.FindFirstBy(r => r.TerminalCode == model.terminalCode && r.Status == 1);

            if (terminal == null)
                return NotFound("Terminal not found"); //return NoContent();

            try
            {
                var sms = new Sms
                {
                    SMSSENDER_ID = 1,
                    DEVICE_TYPE = model.deviceType,
                    TERMINAL_CODE = model.terminalCode,
                    PRIORITY = 1,
                    RECEIVER_GSM = model.receiverGsm,
                    TEXT = model.text,
                    STATUS = 0,
                    INSERTDATE = DateTime.Now,
                    AUTHCODE = model.authcode,
                    BATCH_NO = model.batchNo,
                    STAN = model.stan,
                    TX_DATE = model.txDate,
                    TX_AMOUNT = model.txAmount
                };

                _unitOfWork.Repository<Sms>().Add(sms);
                _unitOfWork.Commit(3);
                return Ok(sms.SMS_ID);
            }
            catch (Exception e)
            {
                _logger.Error(e);
                return new StatusCodeResult((int)HttpStatusCode.InternalServerError);
            }
        }
    }
}