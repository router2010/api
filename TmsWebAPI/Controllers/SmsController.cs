using CommonTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Net;
using TmsWebAPI.Infrastructure;
using TmsWebAPI.Infrastructure.Sms;
using TmsWebAPI.Infrastructure.TLV;
using TmsWebAPI.Models.Sms;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;
using Serilog;
namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class SmsController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public SmsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        //[ProducesResponseType(201, Type = typeof(SmsModel))]
        //[ProducesResponseType(400)]
        public IActionResult Create([FromBody] SmsModel model)
        {
            if (model == null)
                return BadRequest("Model is null");

            var claimTerminalCode = User.Claims.Where(r => r.Type == CustomClaimTypes.TerminalCode).FirstOrDefault();
            if (claimTerminalCode == null)
                return BadRequest("Terminal Code claim doesn't exist in the token");

            var claimTerminalDeviceId = User.Claims.Where(r => r.Type == CustomClaimTypes.DeviceId).FirstOrDefault();
            if (claimTerminalDeviceId == null)
                return BadRequest("Terminal device id claim doesn't exist in the token");

            var claimDeviceType = User.Claims.Where(r => r.Type == CustomClaimTypes.DeviceType).FirstOrDefault();
            if (claimDeviceType == null)
                return BadRequest("Terminal device type claim doesn't exist in the token");

            var terminalDevice = _unitOfWork.Repository<TerminalDevice>().FindFirstBy(r => r.TerminalDeviceId == int.Parse(claimTerminalDeviceId.Value));

            if (terminalDevice == null)
                return NotFound("Terminal Device not found"); //return NoContent();

            else if (terminalDevice.Status != (int)Enums.Flag.ACTIVE)
                return NotFound("Terminal Device is not active");

            var terminal = _unitOfWork.TerminalRepository.FindFirstBy(r => r.TerminalCode == claimTerminalCode.Value && r.TerminalId ==terminalDevice.TerminalId);

            if (terminal == null)
                return NotFound("Terminal not found");

            else if (terminal.Status != (int)Enums.Flag.ACTIVE)
                return NotFound("Terminal  is not active");

            string smsTemplateString = null;
            if (!string.IsNullOrEmpty(model.DataField63))
            {
                TLV tlv = new TLV();
                tlv.ParseTlv(Utils.HexToByteArray(model.DataField63));

                SmsOperations smsOperations = new SmsOperations();
                var smsTemplateModel = smsOperations.ParseTlvToSmsTemplateModel(tlv);

                if (smsTemplateModel != null)
                {
                    var terminalContactInfo = _unitOfWork.Repository<Contactinfo>().FindFirstBy(r => r.ObjectId == terminal.TerminalId && r.ObjecttypeId == (int)Enums.ObjectType.Terminal);

                    smsTemplateModel.MerchantName = terminal.SlipName;
                    smsTemplateModel.TownOfMerchant = terminalContactInfo.State;
                    smsTemplateModel.TransactionAmount = model.txAmount;
                    smsTemplateModel.CardNumber = string.Format("**** **** **** {0}", model.pan.Substring(model.pan.Length - 4));
                    smsTemplateModel.ResponseCode = model.ResponseCode;

                    var currency = _unitOfWork.Repository<Currency>().FindFirstBy(r => r.Numericcode == smsTemplateModel.CurrencyCode);
                    if (currency != null)
                        smsTemplateModel.Currency = currency.Alphabeticcode;
                    else
                        smsTemplateModel.Currency = "EUR";

                    smsTemplateString = smsOperations.PrepareSmsTemplate(smsTemplateModel);
                }
            }

            try
            {
                if (!string.IsNullOrEmpty(smsTemplateString))
                {
                    var sms = new Sms
                    {
                        SmssenderId = 1,
                        DeviceType = int.Parse(claimDeviceType.Value),
                        TerminalId = terminal.TerminalId,
                        Priority = 1,
                        ReceiverGsm = model.receiverGsm,
                        Text = smsTemplateString,
                        Status = 0,
                        Insertdate = DateTime.Now,
                        Authcode = model.authcode,
                        BatchNo = model.batchNo,
                        Stan = model.stan,
                        TxDate = model.txDate,
                        TxAmount = model.txAmount
                    };

                    _unitOfWork.Repository<Sms>().Add(sms);
                    _unitOfWork.Commit(3);
                    return Ok(sms.SmsId);
                }
                else
                    return new StatusCodeResult((int)HttpStatusCode.InternalServerError);
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                Log.Error(model.DataField63);
                return new StatusCodeResult((int)HttpStatusCode.InternalServerError);
            }
        }
    }
}