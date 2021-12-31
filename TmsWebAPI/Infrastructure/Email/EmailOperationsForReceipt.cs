using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TmsWebAPI.Infrastructure.Email.Model;
using TmsWebAPI.Models.Transaction;

namespace TmsWebAPI.Infrastructure.Email
{
    public class EmailOperationsForReceipt
    {
        private readonly string dateTimeFormat;

        public EmailOperationsForReceipt(ApplicationSettings applicationSettings)
        {
            dateTimeFormat = applicationSettings.DefaultDateTimeFormat;
        }

        public PurchaseModel ParseTlvToEmailTemplateModel(TLV.TLV tlv, TransactionModel transactionModel)
        {
            if (tlv == null || tlv.ObjectList.Count == 0)
                return null;

            var model = ParseTLVToTemplateModel(tlv, transactionModel);
            if (model == null)
                return null;

            return model;

        }

        private PurchaseModel ParseTLVToTemplateModel(TLV.TLV tlv, TransactionModel transactionModel)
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
       */

            #endregion

            var model = new PurchaseModel();

            var tag00 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "00");
            if (tag00 != null)
                model.Language = Utils.HexStringToString(tag00.ValueStr).Trim();

            var tag01 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "01");
            if (tag01 != null)
                model.TransactionType = Encoding.UTF8.GetString(Utils.HexStringToByteArray(tag01.ValueStr, false)).Trim();

            //var tag06 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "06");
            //if (tag06 != null)
            //    model.ResponseMessageHost = Encoding.UTF8.GetString(Utils.HexStringToByteArray(tag06.ValueStr, false)).Trim();

            var tag08 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "08");
            if (tag08 != null)
                //model.ResponseMessageDisplay = Encoding.UTF8.GetString(Utils.HexStringToByteArray(tag08.ValueStr, false));
                model.ResponseMessage = Encoding.UTF8.GetString(Utils.HexStringToByteArray(tag08.ValueStr, false));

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
                model.ResponseMessage = Encoding.UTF8.GetString(Utils.HexStringToByteArray(tag14.ValueStr, false)).Trim();
            }


            var tag21 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "21");
            if (tag21 != null)
                model.Currency = Utils.HexStringToString(tag21.ValueStr).Trim();

            var tag26 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "26");
            if (tag26 != null)
                model.TIPAmount = (decimal.Parse(Utils.HexStringToString(tag26.ValueStr).Trim()) / 100).ToString("#,##0.00");


            return model;
        }

        private IEnumerable<string> Split(string str, int chunkSize)
        {
            return Enumerable.Range(0, str.Length / chunkSize).Select(i => str.Substring(i * chunkSize, chunkSize));
        }

        public string PrepareEmailTemplate(PurchaseModel model)
        {
            return PrepareEmailTemplateForPurchase(model);
        }

        private string PrepareEmailTemplateForPurchase(PurchaseModel model)
        {
            if (model == null)
                return null;

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", string.Format("{0}-{1}.txt", "Receipt", model.Language));

            var template = File.ReadAllText(filePath);

            template = template.Replace("{MerchantName}", model.MerchantName)
                .Replace("{MerchantAddress} ", model.MerchantAddress)
                .Replace("{MerchantCity}", model.MerchantCity)
                .Replace("{TransactionDateTime}", model.TransactionDateTime)
                .Replace("{TerminalCode}", model.TerminalCode)
                .Replace("{TransactionType}", model.TransactionType)
                .Replace("{ResponseMessage}", model.ResponseMessage)
                .Replace("{Amount}", model.Amount)
                .Replace("{TIPAmount}", model.TIPAmount)
                .Replace("{Currency}", model.Currency)
                .Replace("{CardType}", model.CardType)
                .Replace("{CardReaderType}", model.CardReaderType)
                .Replace("{CardNumber}", model.CardNumber)
                .Replace("{AID}", model.AID)
                .Replace("{AuthCode}", model.AuthCode)
                .Replace("{ResponseCode}", model.ResponseCode)
                .Replace("{Batch}", model.Batch)
                .Replace("{Stan}", model.Stan)
                .Replace("{TrackNumber}", Guid.NewGuid().ToString())
                .Replace("{SendingDate}", DateTime.Now.ToString(dateTimeFormat));

            string invoiceText = "Variabilný symbol";

            if (model.Language.Equals("EN", StringComparison.OrdinalIgnoreCase))
                invoiceText = "Invoice number";

            string invoiceHtmlTemplate = $"{invoiceText}: <span style='float: right; padding-right: 10px;'> {model.InvoiceNumber} </span><br />";

            if (!string.IsNullOrEmpty(model.InvoiceNumber))
                template = template.Replace("{InvoiceNumber}", invoiceHtmlTemplate);
            else
                template = template.Replace("{InvoiceNumber}", string.Empty);

            return template;
        }
    }
}