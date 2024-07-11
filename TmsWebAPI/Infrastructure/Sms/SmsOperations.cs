using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using TmsWebAPI.Infrastructure.Sms.Model;

namespace TmsWebAPI.Infrastructure.Sms
{
    public class SmsOperations
    {
        public SmsTemplateModel ParseTlvToSmsTemplateModel(TLV.TLV tlv)
        {
            if (tlv == null || tlv.ObjectList.Count == 0)
                return null;

            //var tag10 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "10");
            //if (tag10 == null)
            //    return null;

            //string cardholderGsmNumber = Utils.HexStringToString(tag10.ValueStr).Trim();

            //if (!string.IsNullOrEmpty(cardholderGsmNumber))
            //    cardholderGsmNumber = cardholderGsmNumber.Replace("+", string.Empty).Replace(" ", "");

            //if (cardholderGsmNumber.Substring(0, 2) == "00")
            //    cardholderGsmNumber = cardholderGsmNumber.Substring(2, cardholderGsmNumber.Length - 2);

            //var model = new SmsTemplateModel
            //{
            //    MerchantName = merchantSlipName,
            //    TownOfMerchant = terminalState,
            //    TransactionAmount = txAmount,
            //    CardNumber = string.Format("**** **** **** {0}", pan.Substring(pan.Length - 4)),
            //};

            var model = ParseTLVToSmsTemplateMode(tlv);
            if (model == null)
                return null;

            return model;

            //string template = PrepareSmsTemplate(model);
            //if (!string.IsNullOrEmpty(template))
            //    SendToSMSTable(template, cardholderGsmNumber, terminal.TerminalId, requestModel.Stan, model.TransactionDateTime, model.TransactionAmount);
        }

        private SmsTemplateModel ParseTLVToSmsTemplateMode(TLV.TLV tlv)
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

            var model = new SmsTemplateModel();

            var tag00 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "00");
            if (tag00 != null)
                model.Language = Utils.HexStringToString(tag00.ValueStr).Trim();

            var tag01 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "01");
            if (tag01 != null)
                model.TransactionType = Encoding.UTF8.GetString(Utils.HexStringToByteArray(tag01.ValueStr, false)).Trim();

            var tag02 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "02");
            if (tag02 != null)
                model.AuthCode = Utils.HexStringToString(tag02.ValueStr).Trim();

            var tag04 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "04");
            if (tag04 != null)
                model.InvoiceNumber = Utils.HexStringToString(tag04.ValueStr).Trim();

            //var tag05 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "05");
            //if (tag05 != null)
            //    model.ResponseCode = Utils.HexStringToString(tag05.ValueStr).Trim();

            var tag06 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "06");
            if (tag06 != null)
                model.ResponseResult = Encoding.UTF8.GetString(Utils.HexStringToByteArray(tag06.ValueStr, false)).Trim();

            var tag07 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "07");

            var tag08 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "08");

            //if ((tag07 != null && tag08 != null) && tag08.ValueStr != tag07.ValueStr)
            //{
            //    model.ResponseCode = Utils.HexStringToString(tag07.ValueStr).Trim();
            //    model.ResponseResult = Encoding.UTF8.GetString(Utils.HexStringToByteArray(tag08.ValueStr, false)).Trim();
            //}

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

                    model.TransactionDateTime = new DateTime(year, month, day, hour, min, sec).ToString("yyyy-MM-dd HH:mm:ss");
                }
            }

            var tag13 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "13");
            if (tag13 != null)
                model.CardType = Utils.HexStringToString(tag13.ValueStr).Trim();

            var tag20 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "20");
            if (tag20 != null)
            {
                var posEntryMode = Utils.HexStringToString(tag20.ValueStr).Trim();
                if (!string.IsNullOrEmpty(posEntryMode) && posEntryMode.Length == 3)
                {
                    model.CardReaderType = ParsePosEntryMode(posEntryMode);
                }
            }

            var tag21 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "21");
            if (tag21 != null)
                model.CurrencyCode = Utils.HexStringToString(tag21.ValueStr).Trim();

            return model;
        }

        private string ParsePosEntryMode(string posEntryMode)
        {
            string result = "O";

            string posEntrModeFirst = posEntryMode.Substring(0, 2);

            if (posEntrModeFirst == "01")
                result = "M";
            else if (posEntrModeFirst == "02" || posEntrModeFirst == "90")
                result = "MS";
            else if (posEntrModeFirst == "05" || posEntrModeFirst == "95")
                result = "C";
            else if (posEntrModeFirst == "07" || posEntrModeFirst == "91")
                result = "L";
            else
                result = "O";

            return result;
        }

        public string PrepareSmsTemplate(SmsTemplateModel model)
        {
            if (model == null)
                return null;

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", string.Format("{0}-{1}.txt", "Sms", model.Language));

            var template = File.ReadAllText(filePath);

            string CardNumber = String.Empty;
            var tempCardNumber = model.CardNumber.Replace(" ", "");

            if (tempCardNumber.Length > 5)
            {
                CardNumber = tempCardNumber.Substring(tempCardNumber.Length - 5, 5);
            }
            else
            {
                CardNumber = tempCardNumber;
            }
            template = template.Replace("{TransactionType}", model.TransactionType)
                .Replace("{TransactionAmount}", model.TransactionAmount)
                .Replace("{Currency}", model.Currency)
                .Replace("{MerchantName}", model.MerchantName)
                .Replace("{TownOfMerchant}", model.TownOfMerchant)
                .Replace("{ResponseResult}", model.ResponseResult)
                .Replace("{CardType}", model.CardType)
                .Replace("{CardReaderType}", model.CardReaderType)
                .Replace("{CardNumber}", CardNumber)
                .Replace("{TransactionDateTime}", model.TransactionDateTime)
                .Replace("{AuthCode}", model.AuthCode)
                .Replace("{ResponseCode}", model.ResponseCode)
                .Replace("{InvoiceNumber}", model.InvoiceNumber);

            if (string.IsNullOrEmpty(model.AuthCode))
                template = RemoveLineFromTemplate(template, 7);

            if (string.IsNullOrEmpty(model.InvoiceNumber))
                template = template.Remove(template.LastIndexOf(Environment.NewLine, StringComparison.Ordinal));

            if (!model.Language.Equals("EN", StringComparison.OrdinalIgnoreCase))
                template = Utils.RemoveDiacritics(template);

            return template;
        }

        private static string RemoveLineFromTemplate(string template, int linesCount)
        {
            List<string> lines = Regex.Split(template, "\r\n|\r|\n").ToList();
            lines.RemoveAt(linesCount);
            return string.Join(Environment.NewLine, lines.ToArray());
        }
    }
}
