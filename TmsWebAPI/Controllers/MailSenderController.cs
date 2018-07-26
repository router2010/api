using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Mail;
using TmsWebAPI.Extensions.Currency;
using TmsWebAPI.Infrastructure;
using TmsWebAPI.Models.Transaction;
using Verisoft.Applications.BackOffice.Models;
using Verisoft.Applications.BackOffice.Models.Acquirer;
using Verisoft.Applications.BackOffice.Models.Currency;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    //[Authorize]
    public class MailSenderController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private SmtpSettings _smtpSettings { get; set; }

        public MailSenderController(IUnitOfWork unitOfWork, IOptions<SmtpSettings> smtpSettings)
        {
            _unitOfWork = unitOfWork;
            _smtpSettings = smtpSettings.Value;
        }

        [HttpGet]
        public IActionResult MailSender(DataSourceRequest command, AcquirerSearchModel model)
        {
            return Ok();
        }

        [HttpPost]
        public IActionResult Create([FromBody]TransactionModel model, string receiverEmailAddress, string password)
        {
            if (password != "Verisoft1881")
                return Unauthorized();

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Template", "approved.html");

            string htmlTemplate = System.IO.File.ReadAllText(filePath);

            htmlTemplate = htmlTemplate.Replace("@Model.MerchantName", model.MerchantName);
            htmlTemplate = htmlTemplate.Replace("@Model.Address", model.Address);
            htmlTemplate = htmlTemplate.Replace("@Model.City", model.City);
            htmlTemplate = htmlTemplate.Replace("@Model.Date", model.Date);
            htmlTemplate = htmlTemplate.Replace("@Model.Batch", model.Batch);
            htmlTemplate = htmlTemplate.Replace("@Model.Stan", model.Stan);
            htmlTemplate = htmlTemplate.Replace("@Model.TerminalId", model.TerminalId);
            htmlTemplate = htmlTemplate.Replace("@Model.TxType", model.TxType);
            htmlTemplate = htmlTemplate.Replace("@Model.TransactionAmount", model.TransactionAmount);
            htmlTemplate = htmlTemplate.Replace("@Model.Curreny", model.Curreny);
            htmlTemplate = htmlTemplate.Replace("@Model.CardAppName", model.CardAppName);
            htmlTemplate = htmlTemplate.Replace("@Model.PAN", model.PAN);
            htmlTemplate = htmlTemplate.Replace("@Model.SwipeMode", model.SwipeMode);
            htmlTemplate = htmlTemplate.Replace("@Model.CardType", model.CardType);
            htmlTemplate = htmlTemplate.Replace("@Model.Aid", model.Aid);
            htmlTemplate = htmlTemplate.Replace("@Model.AuthCode", model.AuthCode);
            htmlTemplate = htmlTemplate.Replace("@Model.ResponseCode", model.ResponseCode);
            htmlTemplate = htmlTemplate.Replace("@Model.ResultofResponseCode", model.ResponseCode);

            var smtp = new Infrastructure.EmailSender(_smtpSettings)
            {
                Enablessl = _smtpSettings.SSLUsage,
                Ishtml = true,
                Subject = "Transaction Details",
                Body = htmlTemplate,

                To = new List<MailAddress>
                {
                    new MailAddress(receiverEmailAddress),
                },
                From = new MailAddress(_smtpSettings.EmailAddress, _smtpSettings.DisplayName)
            };
            try
            {
                smtp.Send();
                return Ok();
            }
            catch (Exception ex)
            {
                return new StatusCodeResult((int)HttpStatusCode.InternalServerError);
            }
        }

        [HttpPost]
        public IActionResult EOD([FromBody]EODModel model)
        {
            if (model.password != "Verisoft1881")
                return Unauthorized();

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Template", "IntermediateSummary.html");

            string htmlTemplate = System.IO.File.ReadAllText(filePath);

            htmlTemplate = htmlTemplate.Replace("@Model.MerchantName", model.MerchantName);
            htmlTemplate = htmlTemplate.Replace("@Model.Date", model.TxDate);
            htmlTemplate = htmlTemplate.Replace("@Model.Batch", model.Batch);
            htmlTemplate = htmlTemplate.Replace("@Model.Stan", model.Stan);
            htmlTemplate = htmlTemplate.Replace("@Model.TerminalId", model.TerminalId);

            string eodTr = string.Empty;

            foreach (var modelEodData in model.EodDatas)
            {
                eodTr += $"<tr><td class=\"tg-yw4l\"> <b> <span style=\"padding - left: 30px\">  {modelEodData.CardTypeName}<br></b> </span> PRIJATÉ(Received)<br>Počet: <span style=\"float: right; padding - right: 10px;\"> {modelEodData.SaleCount} </span><br> Suma:<span style=\"float: right; padding - right: 10px;\"> {modelEodData.SaleAmount} </span>" +
                    $"<br>VRÁTENÉ(Returned)<br>Počet: <span style=\"float: right; padding - right: 10px;\"> {modelEodData.RefundCount}</span> <br>Suma: <span style=\"float: right; padding - right: 10px;\"> {modelEodData.RefundAmount}</span><br></td></tr>";
            }

            if (model.TerminalTotal != null)
            {
                eodTr += $"<tr><td class=\"tg-yw4l\"> <b> <span style=\"padding - left: 30px\"> TERMINÁL<br></b> </span> PRIJATÉ<br> Počet: <span style=\"float: right; padding - right: 10px;\">  {model.TerminalTotal.SaleCount} </span><br>" +
                         $"Suma:<span style=\"float: right; padding - right: 10px;\"> {model.TerminalTotal.SaleAmount} </span><br>" +
                         $"VRÁTENÉ<br> Počet: <span style=\"float: right; padding - right: 10px;\"> {model.TerminalTotal.RefundCount} </span><br>Suma: <span style=\"float: right; padding - right: 10px;\"> {model.TerminalTotal.RefundAmount} </span></td></tr>";
            }

            htmlTemplate = htmlTemplate.Replace("@Model.Body", eodTr);

            var smtp = new Infrastructure.EmailSender(_smtpSettings)
            {
                Enablessl = _smtpSettings.SSLUsage,
                Ishtml = true,
                Subject = "Transaction Details",
                Body = htmlTemplate,

                To = new List<MailAddress>
                {
                    new MailAddress(model.receiverEmailAddress)
                },
                From = new MailAddress(_smtpSettings.EmailAddress, _smtpSettings.DisplayName)
            };
            try
            {
                smtp.Send();
                return Ok();
            }
            catch (Exception ex)
            {
                return new StatusCodeResult((int)HttpStatusCode.InternalServerError);
            }
        }
    }
}