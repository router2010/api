using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using CommonTypes;
using TmsWebAPI.Infrastructure.Email.Model;
using TmsWebAPI.Models.Transaction;

namespace TmsWebAPI.Infrastructure.Email
{
    public class EmailOperations
    {
        private readonly string dateTimeFormat;

        public EmailOperations()
        {
            dateTimeFormat = "yyyy-MM-dd HH:mm:ss";
        }

        public EmailTemplateModel ParseTlvToEmailTemplateModel(TLV.TLV tlv, EODModel eodModel)
        {
            if (tlv == null || tlv.ObjectList.Count == 0)
                return null;

            var model = ParseTLVToSmsTemplateMode(tlv, eodModel);
            if (model == null)
                return null;

            return model;

        }

        private EmailTemplateModel ParseTLVToSmsTemplateMode(TLV.TLV tlv, EODModel eodModel)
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
                model.ResponseMessageHost = Encoding.UTF8.GetString(Utils.HexStringToByteArray(tag14.ValueStr, false)).Trim();
            }
                

            //var tag15 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "15"); // LOCAL SUMMARY / HOST SUMMARY
            //if (tag15 != null)
            //{
            //    var tempValue = Utils.HexStringToString(tag15.ValueStr).Trim();
            //    if (tempValue.Length == 150)
            //    {
            //        model.Batch = tempValue.Substring(0, 3);
            //        model.Stan = tempValue.Substring(3, 3);

            //        model.TerminalTotal.SaleCount = int.Parse(tempValue.Substring(6, 4));
            //        //+7 RFU
            //        model.TerminalTotal.SaleAmount = (decimal.Parse(tempValue.Substring(17, 12)) / 100).ToString("#,##0.00");

            //        model.TerminalTotal.RefundCount = int.Parse(tempValue.Substring(29, 4));
            //        //+7 RFU
            //        model.TerminalTotal.RefundAmount = (decimal.Parse(tempValue.Substring(40, 12)) / 100).ToString("#,##0.00");

            //        model.TerminalTotal.VoidCount = int.Parse(tempValue.Substring(52, 4));
            //        //+7 RFU
            //        model.TerminalTotal.VoidAmount = (decimal.Parse(tempValue.Substring(63, 12)) / 100).ToString("#,##0.00");

            //        //+6 Batch & Stan

            //        model.HostTotal.SaleCount = int.Parse(tempValue.Substring(81, 4));
            //        //+7 RFU
            //        model.HostTotal.SaleAmount = (decimal.Parse(tempValue.Substring(92, 12)) / 100).ToString("#,##0.00");

            //        model.HostTotal.RefundCount = int.Parse(tempValue.Substring(104, 4));
            //        //+7 RFU
            //        model.HostTotal.RefundAmount = (decimal.Parse(tempValue.Substring(115, 12)) / 100).ToString("#,##0.00");

            //        model.HostTotal.VoidCount = int.Parse(tempValue.Substring(127, 4));
            //        //+7 RFU
            //        model.HostTotal.VoidAmount = (decimal.Parse(tempValue.Substring(138, 12)) / 100).ToString("#,##0.00");
            //    }
            //    model.TxType = Enums.EODTransactionType.EOD;
            //}

            //var tag16 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "16"); // LOCAL SUMMARY
            //if (tag16 != null)
            //{
            //    var tempValue = Utils.HexStringToString(tag16.ValueStr).Trim();
            //    if (tempValue.Length == 75)
            //    {
            //        model.Batch = tempValue.Substring(0, 3);
            //        model.Stan = tempValue.Substring(3, 3);

            //        model.TerminalTotal.SaleCount = int.Parse(tempValue.Substring(6, 4));
            //        //+7 RFU
            //        model.TerminalTotal.SaleAmount = (decimal.Parse(tempValue.Substring(17, 12)) / 100).ToString("#,##0.00");

            //        model.TerminalTotal.RefundCount = int.Parse(tempValue.Substring(29, 4));
            //        //+7 RFU
            //        model.TerminalTotal.RefundAmount = (decimal.Parse(tempValue.Substring(40, 12)) / 100).ToString("#,##0.00");

            //        model.TerminalTotal.VoidCount = int.Parse(tempValue.Substring(52, 4));
            //        //+7 RFU
            //        model.TerminalTotal.VoidAmount = (decimal.Parse(tempValue.Substring(63, 12)) / 100).ToString("#,##0.00");
            //    }
            //    model.TxType = Enums.EODTransactionType.Summary;
            //}

            model.Batch = eodModel.Batch;
            model.Stan = eodModel.Stan;

            if (eodModel.TerminalTotal != null)
            {
                model.TerminalTotal.SaleCount = eodModel.TerminalTotal.SaleCount;
                model.TerminalTotal.SaleAmount = eodModel.TerminalTotal.SaleAmount;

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

            var tag21 = tlv.ObjectList.FirstOrDefault(r => r.TagStr == "21");
            if (tag21 != null)
                model.Currency = Utils.HexStringToString(tag21.ValueStr).Trim();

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


        private string PrepareEmailTemplateForEOD(EmailTemplateModel model)
        {
            if (model == null)
                return null;

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", string.Format("{0}-{1}.txt", "EOD", model.Language));

            var template = File.ReadAllText(filePath);

            template = template.Replace("{MerchantName}", model.MerchantName)
                .Replace("{TransactionDateTime}", model.TransactionDateTime)
                .Replace("{BatchNumber}", model.Batch)
                .Replace("{ReportNumber}", model.Stan)
                .Replace("{TerminalCode}", model.TerminalId)
                .Replace("{TerminalReceivedCount}", model.TerminalTotal.SaleCount.ToString())
                .Replace("{TerminalReceivedAmount}", model.TerminalTotal.SaleAmount)
                .Replace("{TerminalReturnedCount}", model.TerminalTotal.RefundCount.ToString())
                .Replace("{TerminalReturnedAmount}", model.TerminalTotal.RefundAmount)
                .Replace("{HostReceivedCount}", model.HostTotal.SaleCount.ToString())
                .Replace("{HostReceivedAmount}", model.HostTotal.SaleAmount)
                .Replace("{HostReturnedCount}", model.HostTotal.RefundCount.ToString())
                .Replace("{HostReturnedAmount}", model.HostTotal.RefundAmount)
                .Replace("{Currency}", model.Currency)
                .Replace("{HostResponseMessage}", model.ResponseMessageHost)
                .Replace("{TrackNumber}", Guid.NewGuid().ToString())
                .Replace("{SendingDate}", DateTime.Now.ToString(dateTimeFormat));

            template = template.Replace("{CardTypesModel}", PrepareCardTypeForEOD(model));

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
                .Replace("{TerminalReceivedCount}", model.TerminalTotal.SaleCount.ToString())
                .Replace("{TerminalReceivedAmount}", model.TerminalTotal.SaleAmount)
                .Replace("{TerminalReturnedCount}", model.TerminalTotal.RefundCount.ToString())
                .Replace("{TerminalReturnedAmount}", model.TerminalTotal.RefundAmount)
                .Replace("{Currency}", model.Currency)
                .Replace("{HostResponseMessage}", model.ResponseMessageHost)
                .Replace("{TrackNumber}", Guid.NewGuid().ToString())
                .Replace("{SendingDate}", DateTime.Now.ToString(dateTimeFormat));

            template = template.Replace("{CardTypesModel}", PrepareCardTypeForSummary(model));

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