using CommonTypes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using System.Net;
using Microsoft.AspNetCore.Authorization;
using TmsWebAPI.Infrastructure;
using TmsWebAPI.Infrastructure.Email;
using TmsWebAPI.Infrastructure.TLV;
using TmsWebAPI.Models.Transaction;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class MailSenderController : BaseController
    {
        private SmtpSettings _smtpSettings { get; set; }
        private ApplicationSettings _applicationSettings { get; set; }
        private readonly IUnitOfWork _unitOfWork;
        private readonly Log.ILogger _logger;

        public MailSenderController(IOptions<SmtpSettings> smtpSettings, IOptions<ApplicationSettings> applicationSettings, IUnitOfWork unitOfWork, Log.ILogger logger)
        {
            _smtpSettings = smtpSettings.Value;
            _applicationSettings = applicationSettings.Value;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        // We will not use this method anymore because we send an email for all kind of transaction types.
        [HttpPost("Purchase")]
        public IActionResult Purchase(string receiverEmailAddress, [FromBody]TransactionModel model)
        {
            return Receipt(receiverEmailAddress, model);
        }

        [HttpPost("Receipt")]
        public IActionResult Receipt(string receiverEmailAddress, [FromBody]TransactionModel model)
        {
            if (model == null)
                return BadRequest("model is null");

            var claimTerminalCode = User.Claims.FirstOrDefault(r => r.Type == CustomClaimTypes.TerminalCode);
            if (claimTerminalCode == null)
                return BadRequest("Terminal Code claim doesn't exist in the token");

            var claimDeviceType = User.Claims.FirstOrDefault(r => r.Type == CustomClaimTypes.DeviceType);
            if (claimDeviceType == null)
                return BadRequest("Terminal device type claim doesn't exist in the token");

            var terminal = _unitOfWork.TerminalRepository.FindFirstBy(r => r.TerminalCode == claimTerminalCode.Value);

            if (terminal == null)
                return NotFound("Terminal not found");
            else if (terminal.Status != (int)Enums.Flag.ACTIVE)
                return NotFound("Terminal is not active");

            string subject = "Potvrdenie o transakcii";
            string content = string.Empty;

            if (!string.IsNullOrEmpty(model.DataField63))
            {
                TLV tlv = new TLV();
                tlv.ParseTlv(Utils.HexToByteArray(model.DataField63));

                var emailOperations = new EmailOperationsForReceipt(_applicationSettings);
                var emailTemplateModelForPurchase = emailOperations.ParseTlvToEmailTemplateModel(tlv, model);

                if (emailTemplateModelForPurchase != null)
                {
                    emailTemplateModelForPurchase.TerminalCode = terminal.TerminalCode;
                    emailTemplateModelForPurchase.MerchantName = terminal.SlipName;
                    emailTemplateModelForPurchase.Amount = model.Amount;
                    emailTemplateModelForPurchase.InvoiceNumber = model.InvoiceNumber;
                    emailTemplateModelForPurchase.CardType = model.CardType;
                    emailTemplateModelForPurchase.AID = model.Aid;
                    emailTemplateModelForPurchase.AuthCode = model.AuthCode;
                    emailTemplateModelForPurchase.ResponseCode = model.ResponseCode;
                    emailTemplateModelForPurchase.Batch = model.Batch;
                    emailTemplateModelForPurchase.Stan = model.Stan;
                    emailTemplateModelForPurchase.CardNumber = string.Format("**** **** **** {0}", model.PAN.Substring(model.PAN.Length - 4)); ;
                    emailTemplateModelForPurchase.CardType = model.CardType;
                    emailTemplateModelForPurchase.CardReaderType = model.SwipeMode;
                    emailTemplateModelForPurchase.ResponseMessage = model.TxResult;

                    var currency = _unitOfWork.CurrencyRepository.FindFirstBy(r => r.Numericcode == emailTemplateModelForPurchase.Currency);

                    if (currency != null)
                        emailTemplateModelForPurchase.Currency = currency.Alphabeticcode;
                    else
                        emailTemplateModelForPurchase.Currency = _applicationSettings.DefaultCurrencySymbol;

                    var terminalContactInfo = _unitOfWork.Repository<Contactinfo>().FindFirstBy(r => r.ObjectId == terminal.TerminalId && r.ObjecttypeId == (int)Enums.ObjectType.Terminal);

                    if (terminalContactInfo != null)
                    {
                        emailTemplateModelForPurchase.MerchantCity = terminalContactInfo.City;
                        emailTemplateModelForPurchase.MerchantAddress = terminalContactInfo.Address;
                    }

                    content = emailOperations.PrepareEmailTemplate(emailTemplateModelForPurchase);

                    if (emailTemplateModelForPurchase.Language.Equals("EN", StringComparison.OrdinalIgnoreCase))
                        subject = "Transaction details";
                }
            }

            if (!string.IsNullOrEmpty(content))
            {
                Email mail = new Email
                {
                    EMAILSENDER_ID = _smtpSettings.SenderId,
                    DEVICE_TYPE = int.Parse(claimDeviceType.Value),
                    TERMINAL_ID = terminal.TerminalId,
                    PRIORITY = 1,
                    RECEIVER = receiverEmailAddress,
                    SUBJECT = subject,
                    CONTENT = content,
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
                    _logger.Error(model.DataField63);
                    return new StatusCodeResult((int)HttpStatusCode.InternalServerError);
                }
            }
            else
            {
                return new StatusCodeResult((int)HttpStatusCode.InternalServerError);
            }
        }

        [HttpPost("EOD")]
        public IActionResult EOD([FromBody]EODModel model)
        {
            if (model == null)
                return BadRequest("Model is null");

            var claimDeviceType = User.Claims.Where(r => r.Type == CustomClaimTypes.DeviceType).FirstOrDefault();
            if (claimDeviceType == null)
                return BadRequest("Terminal device type claim doesn't exist in the token");

            var terminal = _unitOfWork.TerminalRepository.FindFirstBy(r => r.TerminalCode == model.TerminalId);

            if (terminal == null)
                return NotFound("Terminal not found"); //return NoContent();

            else if (terminal.Status != (int)Enums.Flag.ACTIVE)
                return NotFound("Terminal is not active");

            string smsTemplateString = null;
            string emailSubject = null;
            if (!string.IsNullOrEmpty(model.DataField63))
            {
                _logger.Info(model.DataField63);

                TLV tlv = new TLV();
                tlv.ParseTlv(Utils.HexToByteArray(model.DataField63));

                EmailOperations emailOperations = new EmailOperations();
                var emailTemplateModel = emailOperations.ParseTlvToEmailTemplateModel(tlv, model);

                if (emailTemplateModel != null)
                {
                    var merchant = _unitOfWork.MerchantRepository.FindFirstBy(r => r.MerchantId == terminal.MerchantId);

                    emailTemplateModel.TerminalId = terminal.TerminalCode;
                    emailTemplateModel.MerchantName = merchant.Name;

                    var currency = _unitOfWork.Repository<Currency>().FindFirstBy(r => r.Numericcode == emailTemplateModel.Currency);
                    if (currency != null)
                        emailTemplateModel.Currency = currency.Alphabeticcode;
                    else
                        emailTemplateModel.Currency = "EUR";

                    smsTemplateString = emailOperations.PrepareEmailTemplate(emailTemplateModel);

                    if (emailTemplateModel.Language.Equals("EN", StringComparison.OrdinalIgnoreCase) && emailTemplateModel.TxType == Enums.EODTransactionType.EOD) // EOD in English
                        emailSubject = "MPOS: EOD Details";
                    else if (!emailTemplateModel.Language.Equals("EN", StringComparison.OrdinalIgnoreCase) && emailTemplateModel.TxType == Enums.EODTransactionType.EOD)
                        emailSubject = "MPOS: Uzávierka";
                    else if (emailTemplateModel.Language.Equals("EN", StringComparison.OrdinalIgnoreCase) && emailTemplateModel.TxType == Enums.EODTransactionType.Summary) // Summary in English
                        emailSubject = "MPOS: Summary";
                    else if (!emailTemplateModel.Language.Equals("EN", StringComparison.OrdinalIgnoreCase) && emailTemplateModel.TxType == Enums.EODTransactionType.Summary)
                        emailSubject = "MPOS: Medzisúčet";
                }
            }

            try
            {
                if (!string.IsNullOrEmpty(smsTemplateString))
                {
                    var email = new Email
                    {
                        EMAILSENDER_ID = _smtpSettings.SenderId,
                        DEVICE_TYPE = int.Parse(claimDeviceType.Value),
                        TERMINAL_ID = terminal.TerminalId,
                        PRIORITY = 1,
                        RECEIVER = model.receiverEmailAddress,
                        SUBJECT = emailSubject,
                        CONTENT = smsTemplateString,
                        STATUS = 0,
                        INSERTDATE = DateTime.Now,
                    };

                    _unitOfWork.Repository<Email>().Add(email);
                    _unitOfWork.Commit(3);
                    return Ok(email.EMAIL_ID);
                }
                else
                    return new StatusCodeResult((int)HttpStatusCode.InternalServerError);
            }
            catch (Exception e)
            {
                _logger.Error(e);
                _logger.Error(model.DataField63);
                return new StatusCodeResult((int)HttpStatusCode.InternalServerError);
            }
        }
    }
}