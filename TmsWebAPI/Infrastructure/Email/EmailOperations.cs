using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using CommonTypes;
using TmsWebAPI.Infrastructure.Email.Model;
using TmsWebAPI.Models.Transaction;
using Verisoft.EntityLibrary;
using Verisoft.Modules.Services.IsoMessage.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Infrastructure.Email
{
    public class EmailOperations
    {
        private readonly string dateTimeFormat;
        private readonly IUnitOfWork _unitOfWork;

        public EmailOperations(IUnitOfWork unitOfWork)
        {
            dateTimeFormat = "yyyy-MM-dd HH:mm:ss";
            _unitOfWork = unitOfWork;
        }

        public EmailTemplateModel ParseTlvToEmailTemplateModel(TLV.TLV tlv, EODModel eodModel)
        {
            if (tlv == null || tlv.ObjectList.Count == 0)
                return null;

            var model = ParseTLVToTemplateModel(tlv, eodModel);
            if (model == null)
                return null;

            return model;

        }

        private EmailTemplateModel ParseTLVToTemplateModel(TLV.TLV tlv, EODModel eodModel)
        {
            #region TAGS
            /*
          PDS 00 - LANGUAGE
          PDS 01 – TRANS TYPE
          PDS 02 - AUTH NO
          PDS 03 - MAC SIA – (Authentication Code)
          PDS 04 - INVOICE NO
          PDS 05 – RespCode Host
          PDS 06 – RespMessage Host
          PDS 07 – RespCode
          PDS 08 – RespMessage D
          PDS 09 – Pin Entry Info
          PDS 10 – Card Holder Phone
          PDS 11 – TXN DATE YYYYMMDD
          PDS 12 – TXN TIME HHmmSS
          PDS 13 – Card Type Name
          PDS 14 – RespMessage P
          PDS 15 – LOCAL SUMMARY / HOST SUMMARY
          PDS 16 – LOCAL SUMMARY
          PDS 17 – Card Totals
          PDS 26 – TIP Amount
       */
            #endregion

            var model = new EmailTemplateModel();

            var tag00 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "00");
            if (tag00 != null)
                model.Language = Utils.HexStringToString(tag00.ValueStr).Trim();

            var tag01 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "01");
            if (tag01 != null)
                model.Title = Encoding.UTF8.GetString(Utils.HexStringToByteArray(tag01.ValueStr, false)).Trim();



            var tag06 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "06");
            if (tag06 != null)
                model.ResponseMessageHost = Encoding.UTF8.GetString(Utils.HexStringToByteArray(tag06.ValueStr, false)).Trim();

            var tag08 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "08");
            if (tag08 != null)
                model.ResponseMessageDisplay = Encoding.UTF8.GetString(Utils.HexStringToByteArray(tag08.ValueStr, false));

            string date = null;
            var tag11 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "11");
            if (tag11 != null)
                date = Utils.HexStringToString(tag11.ValueStr).Trim();

            string time = null;
            var tag12 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "12");
            if (tag12 != null)
                time = Utils.HexStringToString(tag12.ValueStr).Trim();

            if (!string.IsNullOrEmpty(date) && !string.IsNullOrEmpty(time))
            {
                int year, month, day, hour, min, sec;
                if (date.Length == 8 && time.Length == 6)
                {
                    year = int.Parse(date.Substring(0, 4));
                    month = int.Parse(date.Substring(4, 2));
                    day = int.Parse(date.Substring(6, 2));

                    hour = int.Parse(time.Substring(0, 2));
                    min = int.Parse(time.Substring(2, 2));
                    sec = int.Parse(time.Substring(4, 2));

                    model.TransactionDateTime = new DateTime(year, month, day, hour, min, sec).ToString(dateTimeFormat);
                }
            }

            var tag14 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "14");
            if (tag14 != null)
            {
                model.ResponseMessagePrint = Encoding.UTF8.GetString(Utils.HexStringToByteArray(tag14.ValueStr, false)).Trim();
                // model.ResponseMessageHost = Encoding.UTF8.GetString(Utils.HexStringToByteArray(tag14.ValueStr, false)).Trim();
            }


            model.Batch = eodModel.Batch;
            model.Stan = eodModel.Stan;

            if (eodModel.TerminalTotal != null)
            {
                model.TerminalTotal.SaleCount = eodModel.TerminalTotal.SaleCount;
                model.TerminalTotal.SaleAmount = eodModel.TerminalTotal.SaleAmount;

                var tag26 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "26");
                if (tag26 != null)
                {
                    model.TerminalTotal.TIPAmount = (decimal.Parse(Utils.HexStringToString(tag26.ValueStr).Trim()) / 100).ToString("#,##0.00");
                }

                model.TerminalTotal.VoidCount = eodModel.TerminalTotal.VoidCount;
                model.TerminalTotal.VoidAmount = eodModel.TerminalTotal.VoidAmount;

                model.TerminalTotal.RefundCount = eodModel.TerminalTotal.RefundCount;
                model.TerminalTotal.RefundAmount = eodModel.TerminalTotal.RefundAmount;

                model.TerminalTotal.TotalCount = eodModel.TerminalTotal.TotalCount;
            }

            if (eodModel.HostTotal != null)
            {
                model.HostTotal.SaleCount = eodModel.HostTotal.SaleCount;
                model.HostTotal.SaleAmount = eodModel.HostTotal.SaleAmount;

                model.HostTotal.VoidCount = eodModel.HostTotal.VoidCount;
                model.HostTotal.VoidAmount = eodModel.HostTotal.VoidAmount;

                model.HostTotal.RefundCount = eodModel.HostTotal.RefundCount;
                model.HostTotal.RefundAmount = eodModel.HostTotal.RefundAmount;

                model.HostTotal.TotalCount = eodModel.HostTotal.TotalCount;
            }


            model.TxType = (Enums.EODTransactionType)eodModel.TxType;

            foreach (var eodData in eodModel.EodDatas)
            {
                model.EodDatas.Add(new EODDetailModel
                {
                    TotalCount = eodData.TotalCount,
                    CardTypeName = eodData.CardTypeName,

                    SaleCount = eodData.SaleCount,
                    SaleAmount = eodData.SaleAmount, // string.IsNullOrEmpty(eodData.SaleAmount) ? "0.00" : (decimal.Parse(eodData.SaleAmount) /100).ToString("#,##0.00"),

                    VoidCount = eodData.VoidCount,
                    VoidAmount = eodData.VoidAmount, //string.IsNullOrEmpty(eodData.VoidAmount) ? "0.00" : (decimal.Parse(eodData.VoidAmount) / 100).ToString("#,##0.00"),

                    RefundCount = eodData.RefundCount,
                    RefundAmount = eodData.RefundAmount //string.IsNullOrEmpty(eodData.RefundAmount) ? "0.00" : (decimal.Parse(eodData.RefundAmount) / 100).ToString("#,##0.00")
                });

            }


            //var tag17 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "17"); // Card Totals
            //if (tag17 != null)
            //{
            //    var cardTypeList = Split(tag17.ValueStr, 54);

            //    if (cardTypeList != null)
            //    {
            //        foreach (var cardType in cardTypeList)
            //        {
            //            int cardTypeId = int.Parse(cardType.Substring(4, 2));

            //            if (cardTypeId == 0)
            //                continue;

            //            model.EodDatas.Add(new EODDetailModel
            //            {
            //                TotalCount = int.Parse(cardType.Substring(0, 4)),
            //                CardTypeName = cardTypeId == 1 ? "VISA" : "MASTERCARD",

            //                SaleCount = int.Parse(cardType.Substring(6, 4)),
            //                SaleAmount = (decimal.Parse(cardType.Substring(10, 12)) / 100).ToString("#,##0.00"),

            //                VoidCount = int.Parse(cardType.Substring(22, 4)),
            //                VoidAmount = (decimal.Parse(cardType.Substring(26, 12)) / 100).ToString("#,##0.00"),

            //                RefundCount = int.Parse(cardType.Substring(38, 4)),
            //                RefundAmount = (decimal.Parse(cardType.Substring(42, 12)) / 100).ToString("#,##0.00")
            //            });
            //        }
            //    }
            //}
            var tag18 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "18");
            if (tag18 != null)
            {
                model.Batch = Utils.HexStringToString(tag18.ValueStr).Trim();
            }
            var tag19 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "19");
            if (tag19 != null)
            {
                model.Stan = Utils.HexStringToString(tag19.ValueStr).Trim();
            }

            var tag24 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "24"); // Batch Track Id
            if (tag24 != null)
            {
                model.BatchTrackId = Utils.HexStringToString(tag24.ValueStr).Trim();
            }

            var tag21 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "21");
            if (tag21 != null)
                model.Currency = Utils.HexStringToString(tag21.ValueStr).Trim();

            model.TrackNo = Guid.NewGuid().ToString();
            model.SecurityCode = CalculateSecurityCode(model);

            return model;
        }

        private IEnumerable<string> Split(string str, int chunkSize)
        {
            return Enumerable.Range(0, str.Length / chunkSize).Select(i => str.Substring(i * chunkSize, chunkSize));
        }

        public string PrepareEmailTemplate(EmailTemplateModel model)
        {
            string template = string.Empty;
            if (model.TxType == Enums.EODTransactionType.EOD)
                template = PrepareEmailTemplateForEOD(model);
            else
                template = PrepareEmailTemplateForSummary(model);

            return template;
        }
        private string ReplaceTurkishCharacters(string value)
        {
            return value.ToLower().Replace("ı", "i").Replace("ö", "o").Replace("ü", "u").Replace("ç", "c").Replace("ş", "s").Replace("ğ", "g");
        }
        private string CalculateSecurityCode(EmailTemplateModel model)
        {
            var txDate = DateTime.Parse(model.TransactionDateTime).ToString("yyyy-MM-dd");
            var trackNumber = model.TrackNo;
            var batch = model.Batch.PadLeft(4, '0');
            var stan = model.Stan.PadLeft(6, '0');
            var terminalId = model.TerminalId;
            var terminalSaleCount = model.TerminalTotal.SaleCount.ToString().PadLeft(6, '0');
            var terminalSaleAmount = model.TerminalTotal.SaleAmount.ToString().Replace(",", "").Replace(".", "").PadLeft(12, '0');
            var terminalRefundCount = model.TerminalTotal.RefundCount.ToString().PadLeft(6, '0');
            var terminalRefundAmount = model.TerminalTotal.RefundAmount.ToString().Replace(",", "").Replace(".", "").PadLeft(12, '0');

            string input = batch + terminalRefundAmount + txDate + terminalRefundCount + stan + terminalId + terminalSaleCount + trackNumber + terminalSaleAmount;
            string value = ReplaceTurkishCharacters(input);

            var hash = new SHA1Managed().ComputeHash(Encoding.UTF8.GetBytes(value));

            return string.Concat(hash.Select(b => b.ToString("X2")));

        }
        private string PrepareTransactionDetails(EmailTemplateModel model)
        {
            if (model == null)
                return null;

            List<TransactionDetailModel> transactionList = null;

            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", string.Format("{0}-{1}.txt", "EOD-Detail", model.Language));

            var template = System.IO.File.ReadAllText(filePath);


            var txnDetailList = _unitOfWork.IsoMessageRepository.GetTransactionDetails(model.DeviceSerialNo, model.BatchTrackId);
            if (txnDetailList != null)
            {
                if (txnDetailList.Any())
                {
                    transactionList = txnDetailList;
                }

            }

            if (transactionList == null)
                return null;

            string details = null;

            foreach (var txn in transactionList)
            {

                string templateRaw = template.ToString();

                templateRaw = templateRaw.Replace("{Transaction_Name}", string.IsNullOrEmpty(txn.TXN_TYPE) ? "" : txn.TXN_TYPE.Trim())
                .Replace("{CardNumber}", string.IsNullOrEmpty(txn.CONVERTED_CARD_NO) ? "" : txn.CONVERTED_CARD_NO.Trim())
                .Replace("{Transaction_Date}", string.IsNullOrEmpty(txn.CONVERTED_DATETIME) ? "" : txn.CONVERTED_DATETIME.Trim())
                .Replace("{Invoice_Number}", string.IsNullOrEmpty(txn.INVOICE) ? "" : "VS " + txn.INVOICE.Trim())
                .Replace("{TIP_Amount}", string.IsNullOrEmpty(txn.TIP_AMOUNT)||decimal.Parse(txn.TIP_AMOUNT.Trim())<=0 ? "" : "TIP " + (decimal.Parse(txn.TIP_AMOUNT.Trim()) / 100).ToString("#,##0.00") + " "+txn.CURRENCY.Trim())
                .Replace("{Amount}", string.IsNullOrEmpty(txn.CONVERTED_AMOUNT) ? "" : txn.CONVERTED_AMOUNT.Trim())
                .Replace("{Currency}", string.IsNullOrEmpty(txn.CURRENCY) ? "" : txn.CURRENCY.Trim())
                .Replace("{Authorisation_Code}", string.IsNullOrEmpty(txn.AUTH_NO) ? "" : txn.AUTH_NO.Trim());

                details += templateRaw;
            }


            return details;
        }

        private string PrepareEmailTemplateForEOD(EmailTemplateModel model)
        {
            if (model == null)
                return null;

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", string.Format("{0}-{1}.txt", "EOD", model.Language));

            var template = File.ReadAllText(filePath);

            var transactionDetails = PrepareTransactionDetails(model);

            if (transactionDetails == null)
            {
                transactionDetails = "";
            }

            template = template.Replace("{MerchantName}", model.MerchantName)
                .Replace("{TransactionDateTime}", model.TransactionDateTime)
                .Replace("{BatchNumber}", model.Batch)
                .Replace("{ReportNumber}", model.Stan)
                .Replace("{TerminalCode}", model.TerminalId)
                .Replace("{TerminalReceivedCount}", model.TerminalTotal.SaleCount.ToString())
                .Replace("{TerminalReceivedAmount}", model.TerminalTotal.SaleAmount)
                .Replace("{TerminalReturnedCount}", model.TerminalTotal.RefundCount.ToString())
                .Replace("{TerminalReturnedAmount}", model.TerminalTotal.RefundAmount)
                .Replace("{Currency}", model.Currency)
                .Replace("{HostResponseMessage}", model.ResponseMessageHost)
                .Replace("{TrackNumber}", model.TrackNo)
                .Replace("{HostReceivedCount}", model.HostTotal.SaleCount.ToString())
                .Replace("{HostReceivedAmount}", model.HostTotal.SaleAmount)
                .Replace("{HostReturnedCount}", model.HostTotal.RefundCount.ToString())
                .Replace("{HostReturnedAmount}", model.HostTotal.RefundAmount)
                .Replace("{ResponseMessagePrint}", string.IsNullOrEmpty(model.ResponseMessagePrint) ? "" : "<br/>" + model.ResponseMessagePrint)
                .Replace("{SendingDate}", DateTime.Now.ToString(dateTimeFormat))
                .Replace("{SecurityCode}", CalculateSecurityCode(model))
                .Replace("{Transaction_Details}", transactionDetails);

            template = template.Replace("{CardTypesModel}", PrepareCardTypeForEOD(model));

            string tipAmountHtmlTemplate = $"TIP:<span style='float: right; padding - right: 10px; '> {model.TerminalTotal.TIPAmount} {model.Currency}</span><br />";

            if (!string.IsNullOrEmpty(model.TerminalTotal.TIPAmount))
                template = template.Replace("{TerminalReceivedTIP}", tipAmountHtmlTemplate);
            else
                template = template.Replace("{TerminalReceivedTIP}", string.Empty);

            return template;
        }

        private string PrepareCardTypeForEOD(EmailTemplateModel model)
        {
            if (model == null)
                return null;

            if (!model.EodDatas.Any())
                return null;

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", string.Format("{0}-{1}.txt", "EOD-CardType", model.Language));

            var template = File.ReadAllText(filePath);

            string cardTypeHtmlStringModel = null;
            foreach (var eodDetailModel in model.EodDatas)
            {
                cardTypeHtmlStringModel += template.Replace("{CardTypeName}", eodDetailModel.CardTypeName)
                    .Replace("{CardTypeReceivedCount}", eodDetailModel.SaleCount.ToString())
                    .Replace("{CardTypeReceivedAmount}", eodDetailModel.SaleAmount)
                    .Replace("{CardTypeReturnedCount}", eodDetailModel.RefundCount.ToString())
                    .Replace("{CardTypeReturnedAmount}", eodDetailModel.RefundAmount)
                    .Replace("{Currency}", model.Currency);
            }

            return cardTypeHtmlStringModel;
        }

        private string PrepareEmailTemplateForSummary(EmailTemplateModel model)
        {
            if (model == null)
                return null;

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", string.Format("{0}-{1}.txt", "Summary", model.Language));

            var template = File.ReadAllText(filePath);

            template = template.Replace("{MerchantName}", model.MerchantName)
                .Replace("{TransactionDateTime}", model.TransactionDateTime)
                .Replace("{TerminalCode}", model.TerminalId)
                .Replace("{BatchNumber}", model.Batch)
                .Replace("{ReportNumber}", model.Stan)
                .Replace("{TerminalReceivedCount}", model.TerminalTotal.SaleCount.ToString())
                .Replace("{TerminalReceivedAmount}", model.TerminalTotal.SaleAmount)
                .Replace("{TerminalReturnedCount}", model.TerminalTotal.RefundCount.ToString())
                .Replace("{TerminalReturnedAmount}", model.TerminalTotal.RefundAmount)
                .Replace("{Currency}", model.Currency)
                .Replace("{HostResponseMessage}", model.ResponseMessageHost)
                .Replace("{ResponseMessagePrint}", string.IsNullOrEmpty(model.ResponseMessagePrint) ? "" : "<br/>" + model.ResponseMessagePrint)
                .Replace("{TrackNumber}", model.TrackNo)
                .Replace("{SendingDate}", DateTime.Now.ToString(dateTimeFormat))
                .Replace("{SecurityCode}", CalculateSecurityCode(model));

            template = template.Replace("{CardTypesModel}", PrepareCardTypeForSummary(model));

            string tipAmountHtmlTemplate = $"TIP:<span style='float: right; padding - right: 10px; '> {model.TerminalTotal.TIPAmount} {model.Currency}</span><br />";

            if (!string.IsNullOrEmpty(model.TerminalTotal.TIPAmount))
                template = template.Replace("{TerminalReceivedTIP}", tipAmountHtmlTemplate);
            else
                template = template.Replace("{TerminalReceivedTIP}", string.Empty);

            return template;
        }

        private string PrepareCardTypeForSummary(EmailTemplateModel model)
        {
            if (model == null)
                return null;

            if (!model.EodDatas.Any())
                return null;

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", string.Format("{0}-{1}.txt", "Summary-CardType", model.Language));

            var template = File.ReadAllText(filePath);

            string cardTypeHtmlStringModel = null;
            foreach (var eodDetailModel in model.EodDatas)
            {
                cardTypeHtmlStringModel += template.Replace("{CardTypeName}", eodDetailModel.CardTypeName)
                    .Replace("{CardTypeReceivedCount}", eodDetailModel.SaleCount.ToString())
                    .Replace("{CardTypeReceivedAmount}", eodDetailModel.SaleAmount)
                    .Replace("{CardTypeReturnedCount}", eodDetailModel.RefundCount.ToString())
                    .Replace("{CardTypeReturnedAmount}", eodDetailModel.RefundAmount)
                    .Replace("{Currency}", model.Currency);
            }

            return cardTypeHtmlStringModel;
        }
    }
}