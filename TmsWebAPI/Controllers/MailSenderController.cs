using CommonTypes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Linq;
using System.Net;
using TmsWebAPI.Infrastructure;
using TmsWebAPI.Infrastructure.TLV;
using TmsWebAPI.Models.Transaction;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    //[Authorize]
    public class MailSenderController : BaseController
    {
        private SmtpSettings _smtpSettings { get; set; }
        private readonly IUnitOfWork _unitOfWork;
        private readonly Log.ILogger _logger;

        public MailSenderController(IOptions<SmtpSettings> smtpSettings, IUnitOfWork unitOfWork, Log.ILogger logger)
        {
            _smtpSettings = smtpSettings.Value;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        [HttpPost("Purchase")]
        public IActionResult Purchase(string receiverEmailAddress, [FromBody]TransactionModel model)
        {
            if (model == null)
                return BadRequest("model is null");

            var claimTerminalCode = User.Claims.Where(r => r.Type == CustomClaimTypes.TerminalCode).FirstOrDefault();
            if (claimTerminalCode == null)
                return BadRequest("Terminal Code claim doesn't exist in the token");

            var terminal = _unitOfWork.TerminalRepository.FindFirstBy(r => r.TerminalCode == claimTerminalCode.Value);

            if (terminal == null)
                return NotFound("Terminal not found"); //return NoContent();
            else if (terminal.Status != (int)Enums.Flag.ACTIVE)
                return NotFound("Terminal is not active");

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "approved.html");

            string htmlTemplate = System.IO.File.ReadAllText(filePath);

            htmlTemplate = htmlTemplate.Replace("@Model.MerchantName", model.MerchantName);
            htmlTemplate = htmlTemplate.Replace("@Model.Address", model.Address);
            htmlTemplate = htmlTemplate.Replace("@Model.Date", model.Date);
            htmlTemplate = htmlTemplate.Replace("@Model.Batch", model.Batch);
            htmlTemplate = htmlTemplate.Replace("@Model.Stan", model.Stan);
            htmlTemplate = htmlTemplate.Replace("@Model.TerminalId", terminal.TerminalCode);

            if (!string.IsNullOrEmpty(model.InvoiceNumber))
            {
                string invoiceTemplate = "<tr style=\"height: 23px;\"><td style=\"height: 23px; width: 175px;\"> Invoice Number:</td><td style=\"height: 23px; width: 175px;\">" + model.InvoiceNumber + "</td></tr>";
                htmlTemplate = htmlTemplate.Replace("@Model.InvoiceNumber", invoiceTemplate);
            }
            else
                htmlTemplate = htmlTemplate.Replace("@Model.InvoiceNumber", string.Empty);

            model.PAN = string.Format("**** **** **** {0}", model.PAN.Substring(model.PAN.Length - 4));

            if (!string.IsNullOrEmpty(model.DataField63))
            {
                _logger.Info(model.DataField63);

                TLV tlv = new TLV();
                tlv.ParseTlv(Utils.HexToByteArray(model.DataField63));

                var tag13 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "13");
                if (tag13 != null)
                {
                    if (string.IsNullOrEmpty(model.CardType))
                        model.CardType = Utils.HexStringToString(tag13.ValueStr).Trim();
                }
            }

            if (string.IsNullOrEmpty(model.Curreny))
                model.Curreny = "EUR";

            var merchant = _unitOfWork.MerchantRepository.FindFirstBy(r => r.MerchantId == terminal.MerchantId);
            var terminalContactInfo = _unitOfWork.Repository<Contactinfo>().FindFirstBy(r => r.ObjectId == terminal.TerminalId && r.ObjecttypeId == (int)Enums.ObjectType.Terminal);

            if (merchant != null)
                model.MerchantName = merchant.Name;

            if (terminalContactInfo != null)
                model.City = string.IsNullOrEmpty(terminalContactInfo.State) ? terminalContactInfo.City : terminalContactInfo.State;

            if (string.IsNullOrEmpty(model.City))
            {
                var merchantContactInfo = _unitOfWork.Repository<Contactinfo>().FindFirstBy(r => r.ObjectId == terminal.MerchantId && r.ObjecttypeId == (int)Enums.ObjectType.Merchant);

                if (merchantContactInfo != null)
                    model.City = string.IsNullOrEmpty(merchantContactInfo.State) ? merchantContactInfo.City : merchantContactInfo.State;
            }

            htmlTemplate = htmlTemplate.Replace("@Model.City", model.City);
            htmlTemplate = htmlTemplate.Replace("@Model.TxType", model.TxType);
            htmlTemplate = htmlTemplate.Replace("@Model.TxResult", model.TxResult);
            htmlTemplate = htmlTemplate.Replace("@Model.TransactionAmount", model.TransactionAmount);
            htmlTemplate = htmlTemplate.Replace("@Model.Currency", model.Curreny);
            htmlTemplate = htmlTemplate.Replace("@Model.CardAppName", model.CardAppName);
            htmlTemplate = htmlTemplate.Replace("@Model.PAN", model.PAN);
            htmlTemplate = htmlTemplate.Replace("@Model.SwipeMode", model.SwipeMode);
            htmlTemplate = htmlTemplate.Replace("@Model.CardType", model.CardType);
            htmlTemplate = htmlTemplate.Replace("@Model.Aid", model.Aid);
            htmlTemplate = htmlTemplate.Replace("@Model.AuthCode", model.AuthCode);
            htmlTemplate = htmlTemplate.Replace("@Model.ResponseCode", model.ResponseCode);
            htmlTemplate = htmlTemplate.Replace("@Model.ResultofResponseCode", model.ResponseCode);

            Email mail = new Email
            {
                EMAILSENDER_ID = _smtpSettings.SenderId,
                DEVICE_TYPE = (int)Enums.DeviceType.Android,
                TERMINAL_ID = terminal.TerminalId,
                PRIORITY = 1,
                RECEIVER = receiverEmailAddress,
                SUBJECT = "Transaction Details",
                CONTENT = htmlTemplate,
                STATUS = 0,
                INSERTDATE = DateTime.Now
            };

            _unitOfWork.Repository<Email>().Add(mail);
            try
            {
                _unitOfWork.Commit(3);
                return Ok(mail.EMAIL_ID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                return new StatusCodeResult((int)HttpStatusCode.InternalServerError);
            }
        }

        [HttpPost("EOD")]
        public IActionResult EOD([FromBody]EODModel model)
        {
            if (model == null)
                return BadRequest("Model is null");

            var terminal = _unitOfWork.TerminalRepository.FindFirstBy(r => r.TerminalCode == model.TerminalId);

            if (terminal == null)
                return NotFound("Terminal not found"); //return NoContent();
            else if (terminal.Status != (int)Enums.Flag.ACTIVE)
                return NotFound("Terminal is not active");

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Template", "IntermediateSummary.html");

            string htmlTemplate = System.IO.File.ReadAllText(filePath);

            htmlTemplate = htmlTemplate.Replace("@Model.Title", model.Title);
            htmlTemplate = htmlTemplate.Replace("@Model.MerchantName", model.MerchantName);
            htmlTemplate = htmlTemplate.Replace("@Model.Date", model.TxDate);
            htmlTemplate = htmlTemplate.Replace("@Model.Batch", model.Batch);
            htmlTemplate = htmlTemplate.Replace("@Model.Stan", model.Stan);
            htmlTemplate = htmlTemplate.Replace("@Model.TerminalId", model.TerminalId);

            string eodTr = string.Empty;

            foreach (var modelEodData in model.EodDatas)
            {
                eodTr += $"<tr><td class=\"tg-yw4l\"> <b> <span style=\"padding - left: 30px\">  {modelEodData.CardTypeName}<br></b> </span> PRIJATÉ (Received)<br>Počet: <span style=\"float: right; padding - right: 10px;\"> {modelEodData.SaleCount} </span><br> Suma:<span style=\"float: right; padding - right: 10px;\"> {modelEodData.SaleAmount} €</span>" +
                    $"<br>VRÁTENÉ (Returned)<br>Počet: <span style=\"float: right; padding - right: 10px;\"> {modelEodData.RefundCount}</span> <br>Suma: <span style=\"float: right; padding - right: 10px;\"> {modelEodData.RefundAmount} €</span><br></td></tr>";
            }

            if (model.TerminalTotal != null)
            {
                eodTr += $"<tr><td class=\"tg-yw4l\"> <b> <span style=\"padding - left: 30px\"> TERMINÁL<br></b> </span> PRIJATÉ<br> Počet: <span style=\"float: right; padding - right: 10px;\">  {model.TerminalTotal.SaleCount} </span><br>" +
                         $"Suma:<span style=\"float: right; padding - right: 10px;\"> {model.TerminalTotal.SaleAmount} €</span><br>" +
                         $"VRÁTENÉ<br> Počet: <span style=\"float: right; padding - right: 10px;\"> {model.TerminalTotal.RefundCount} </span><br>Suma: <span style=\"float: right; padding - right: 10px;\"> {model.TerminalTotal.RefundAmount} €</span></td></tr>";
            }

            string bottomMessage;

            if (model.TxType == 1) // EOD
            {
                if (model.HostTotal != null)
                {
                    eodTr += $"<tr><td class=\"tg-yw4l\"> <b> <span style=\"padding - left: 30px\"> HOST<br></b> </span> PRIJATÉ<br> Počet: <span style=\"float: right; padding - right: 10px;\">  {model.HostTotal.SaleCount} </span><br>" +
                             $"Suma:<span style=\"float: right; padding - right: 10px;\"> {model.HostTotal.SaleAmount} €</span><br>" +
                             $"VRÁTENÉ<br> Počet: <span style=\"float: right; padding - right: 10px;\"> {model.HostTotal.RefundCount} </span><br>Suma: <span style=\"float: right; padding - right: 10px;\"> {model.HostTotal.RefundAmount} €</span></td></tr>";
                }
                bottomMessage = "Doklad pre priebežnú kontrolu transakcií prijatých platobným terminálom do momentu vyhotovenia tejto uzávierky.";
            }
            else
            {
                bottomMessage = "Doklad pre priebežnú kontrolu transakcií zrealizovaných kartou do momentu vyhotovenia tohto medzisúčtu.";
            }

            htmlTemplate = htmlTemplate.Replace("@Model.Body", eodTr);
            htmlTemplate = htmlTemplate.Replace("@Model.BottomMessage", bottomMessage);

            Verisoft.EntityLibrary.Model.Email mail = new Verisoft.EntityLibrary.Model.Email
            {
                EMAILSENDER_ID = _smtpSettings.SenderId,
                DEVICE_TYPE = (int)Enums.DeviceType.Android,
                TERMINAL_ID = terminal.TerminalId,
                PRIORITY = 1,
                RECEIVER = model.receiverEmailAddress,
                SUBJECT = "EOD Details",
                CONTENT = htmlTemplate,
                STATUS = 0,
                INSERTDATE = DateTime.Now
            };

            _unitOfWork.Repository<Verisoft.EntityLibrary.Model.Email>().Add(mail);
            try
            {
                _unitOfWork.Commit(3);
                return Ok(mail.EMAIL_ID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                return new StatusCodeResult((int)HttpStatusCode.InternalServerError);
            }
        }
    }
}