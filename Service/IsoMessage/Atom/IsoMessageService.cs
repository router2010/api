using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Verisoft.EntityLibrary;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.IsoMessage.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.IsoMessage.Atom
{
    public class IsoMessageService : GenericRepository<IsoMessageDetail>, IIsoMessageRepository
    {
        public IsoMessageService(TmsContext stockTrackingEntities) : base(stockTrackingEntities)
        {
         
        }
        public List<TransactionDetailModel> GetTransactionDetails(string deviceSerialNo = null, string batchTrackId = null)
        {
            if(string.IsNullOrEmpty(deviceSerialNo) || string.IsNullOrEmpty(batchTrackId))
              return null;

            string tag11 = "11", tag01 = "01", tag02 = "02", tag04 = "04", tag12 = "12",tag18="18", tag19 = "19", tag26 = "26";

            var query = (from isoMessageDetail in Context.IsoMessageDetail


                         join txn in Context.IsoMessageF63Detail on new { dIsoMessageId = isoMessageDetail.IsoMessageId, Tags = tag01 } equals new { dIsoMessageId = txn.IsoMessageId, Tags = txn.Tag} into nameList
                         from txName in nameList.DefaultIfEmpty()

                         join txn2 in Context.IsoMessageF63Detail on new { dIsoMessageId = isoMessageDetail.IsoMessageId, Tags = tag02 } equals new { dIsoMessageId = txn2.IsoMessageId, Tags = txn2.Tag } into authList
                         from authNo in authList.DefaultIfEmpty()

                         join txn3 in Context.IsoMessageF63Detail on new { dIsoMessageId = isoMessageDetail.IsoMessageId, Tags = tag04 } equals new { dIsoMessageId = txn3.IsoMessageId, Tags = txn3.Tag } into invoinceNoList
                         from invoinceNo in invoinceNoList.DefaultIfEmpty()

                         join txn4 in Context.IsoMessageF63Detail on new { dIsoMessageId = isoMessageDetail.IsoMessageId, Tags = tag11 } equals new { dIsoMessageId = txn4.IsoMessageId, Tags = txn4.Tag } into tranDateList
                         from tranDate in tranDateList.DefaultIfEmpty()

                         join txn5 in Context.IsoMessageF63Detail on new { dIsoMessageId = isoMessageDetail.IsoMessageId, Tags = tag12 } equals new { dIsoMessageId = txn5.IsoMessageId, Tags = txn5.Tag } into trantimeList
                         from tranTime in trantimeList.DefaultIfEmpty()

                         join txn6 in Context.IsoMessageF63Detail on new { dIsoMessageId = isoMessageDetail.IsoMessageId, Tags = tag18 } equals new { dIsoMessageId = txn6.IsoMessageId, Tags = txn6.Tag } into batchList
                         from batch in batchList.DefaultIfEmpty()

                         join txn7 in Context.IsoMessageF63Detail on new { dIsoMessageId = isoMessageDetail.IsoMessageId, Tags = tag19 } equals new { dIsoMessageId = txn7.IsoMessageId, Tags = txn7.Tag } into traceList
                         from trace in traceList.DefaultIfEmpty()

                         join txn8 in Context.IsoMessageF63Detail on new { dIsoMessageId = isoMessageDetail.IsoMessageId, Tags = tag26 } equals new { dIsoMessageId = txn8.IsoMessageId, Tags = txn8.Tag } into tipAmountList
                         from tipAmount in tipAmountList.DefaultIfEmpty()

                         join currency in Context.Currency on isoMessageDetail.F49 equals currency.Numericcode
                      
                         from constant in Context.Constant
                         
                         where (
                               constant.ConstantName == "PROC_CODE" && constant.ConstantValue == isoMessageDetail.F03 &&
                               isoMessageDetail.F39 == "00" &&
                               isoMessageDetail.F60 == batchTrackId &&
                               isoMessageDetail.F42 == deviceSerialNo &&
                               isoMessageDetail.Mti != "0400"
                          )
                         select new TransactionDetailModel
                         {
                             BATCH = batch.Value,
                             TRACE = trace.Value,
                             PROC_CODE = isoMessageDetail.F03.Substring(0, 4) + "00",
                             AMOUNT = isoMessageDetail.F04,
                             AUTH_NO = string.IsNullOrEmpty(authNo.Value) ? "" : authNo.Value,
                             CARD_NO = isoMessageDetail.F02,
                             TRAN_DATE = tranDate.Value,
                             INVOICE = string.IsNullOrEmpty(invoinceNo.Value) ? "" : invoinceNo.Value,
                             TIP_AMOUNT = string.IsNullOrEmpty(tipAmount.Value) ? "" : tipAmount.Value,
                             TRAN_TIME = tranTime.Value,
                             CURRENCY = currency.Alphabeticcode,
                             TXN_TYPE = string.IsNullOrEmpty(txName.Value) ? "" : txName.Value.Replace("*KÓPIA*","").Replace("*COPY*", "")

                         }).Distinct().ToList();
            
            return query;
        }

        public List<IsoMessageFinancialModel> GetTransactionListByBatchTrackId(string batchTrackId, string terminalCode, string terminalSerialNo)
        {
            //terminalCode = "UATMPO12";
            //terminalSerialNo = "PP2210000218";
            var result = (from id in Context.IsoMessageDetail
                          join id63_02 in Context.IsoMessageF63Detail on new { isoMessageId = id.IsoMessageId, Tags = "02" } equals new { isoMessageId  = id63_02.IsoMessageId, Tags = id63_02.Tag } into gj02
                          from subId63_02 in gj02.DefaultIfEmpty()

                          join id63_04 in Context.IsoMessageF63Detail on new { isoMessageId = id.IsoMessageId, Tags = "04" } equals new { isoMessageId = id63_04.IsoMessageId, Tags = id63_04.Tag } into gj04
                          from subId63_04 in gj04.DefaultIfEmpty()

                          join id63_05 in Context.IsoMessageF63Detail on new { isoMessageId = id.IsoMessageId, Tags = "05" } equals new { isoMessageId = id63_05.IsoMessageId, Tags = id63_05.Tag } into gj05
                          from subId63_05 in gj05.DefaultIfEmpty()

                          join id63_06 in Context.IsoMessageF63Detail on new { isoMessageId = id.IsoMessageId, Tags = "06" } equals new { isoMessageId = id63_06.IsoMessageId, Tags = id63_06.Tag } into gj06
                          from subId63_06 in gj06.DefaultIfEmpty()

                          join id63_07 in Context.IsoMessageF63Detail on new { isoMessageId = id.IsoMessageId, Tags = "07" } equals new { isoMessageId = id63_07.IsoMessageId, Tags = id63_07.Tag } into gj07
                          from subId63_07 in gj07.DefaultIfEmpty()

                          join id63_08 in Context.IsoMessageF63Detail on new { isoMessageId = id.IsoMessageId, Tags = "08" } equals new { isoMessageId = id63_08.IsoMessageId, Tags = id63_08.Tag } into gj08
                          from subId63_08 in gj08.DefaultIfEmpty()

                          join id63_11 in Context.IsoMessageF63Detail on new { isoMessageId = id.IsoMessageId, Tags = "11" } equals new { isoMessageId = id63_11.IsoMessageId, Tags = id63_11.Tag } into gj11
                          from subId63_11 in gj11.DefaultIfEmpty()

                          join id63_12 in Context.IsoMessageF63Detail on new { isoMessageId = id.IsoMessageId, Tags = "12" } equals new { isoMessageId = id63_12.IsoMessageId, Tags = id63_12.Tag } into gj12
                          from subId63_12 in gj12.DefaultIfEmpty()

                          join id63_13 in Context.IsoMessageF63Detail on new { isoMessageId = id.IsoMessageId, Tags = "13" } equals new { isoMessageId = id63_13.IsoMessageId, Tags = id63_13.Tag } into gj13
                          from subId63_13 in gj13.DefaultIfEmpty()

                          join id63_14 in Context.IsoMessageF63Detail on new { isoMessageId = id.IsoMessageId, Tags = "14" } equals new { isoMessageId = id63_14.IsoMessageId, Tags = id63_14.Tag } into gj14
                          from subId63_14 in gj14.DefaultIfEmpty()

                          join id63_15 in Context.IsoMessageF63Detail on new { isoMessageId = id.IsoMessageId, Tags = "15" } equals new { isoMessageId = id63_15.IsoMessageId, Tags = id63_15.Tag } into gj15
                          from subId63_15 in gj15.DefaultIfEmpty()

                          join id63_18 in Context.IsoMessageF63Detail on new { isoMessageId = id.IsoMessageId, Tags = "18" } equals new { isoMessageId = id63_18.IsoMessageId, Tags = id63_18.Tag } into gj18
                          from subId63_18 in gj18.DefaultIfEmpty()

                          join id63_19 in Context.IsoMessageF63Detail on new { isoMessageId = id.IsoMessageId, Tags = "19" } equals new { isoMessageId = id63_19.IsoMessageId, Tags = id63_19.Tag } into gj19
                          from subId63_19 in gj19.DefaultIfEmpty()

                          join id63_24 in Context.IsoMessageF63Detail on new { isoMessageId = id.IsoMessageId, Tags = "24" } equals new { isoMessageId = id63_24.IsoMessageId, Tags = id63_24.Tag } into gj24
                          from subId63_24 in gj24.DefaultIfEmpty()

                          join id63_26 in Context.IsoMessageF63Detail on new { isoMessageId = id.IsoMessageId, Tags = "26" } equals new { isoMessageId = id63_26.IsoMessageId, Tags = id63_26.Tag } into gj26
                          from subId63_26 in gj26.DefaultIfEmpty()

                          join constant in Context.Constant.Where(x => x.ConstantName == "PROC_CODE") on id.F03.Substring(0, 4) equals constant.ConstantValue into gjconstant
                          from subConstant in gjconstant.DefaultIfEmpty()

                          join currency in Context.Currency on id.F49 equals currency.Numericcode into gjcurrency
                          from subCurrency in gjcurrency.DefaultIfEmpty()

                         where id.F41 == terminalCode && 
                         id.F42 == terminalSerialNo &&
                         id.F60 == batchTrackId &&

                         !(id.Mti == "0800" && Convert.ToInt32(id.F03) >= 900000 && Convert.ToInt32(id.F03) <= 900009) &&
                         !(id.Mti == "0800" && new int[] { 929800, 949801, 949899, 949900 }.Contains(Convert.ToInt32(id.F03)))
                         select new IsoMessageFinancialModel
                         {
                             TERMINAL_ID = id.F41.Trim(),
                             SERIAL_NO = id.F42.Trim(),
                             VERSION = id.F43.Substring(12, 12),
                             MTI = !string.IsNullOrWhiteSpace(id.Mti) ? (id.Mti == "0800" ? "0200":id.Mti):"",
                             PROC_CODE = id.F03.Substring(0,4) + "00",
                             TXN_TYPE = !string.IsNullOrWhiteSpace(id.Mti) ? (id.Mti=="0400" ? "REVERSAL ": "" + (string.IsNullOrWhiteSpace(subConstant.ConstantDisplay) ? "" : subConstant.ConstantDisplay)):"",
                             CARD_NO = string.IsNullOrEmpty(id.F02) ? "": id.F02,
                             AMOUNT = string.IsNullOrWhiteSpace(id.F04) ? "":id.F04,
                             TIP_AMOUNT = !string.IsNullOrWhiteSpace(id.Mti) ? (id.Mti!="0500" ? (string.IsNullOrWhiteSpace(subId63_26.Value)?"":subId63_26.Value):""):"",
                             ENTRY_MODE = string.IsNullOrWhiteSpace(id.F22) ? "" : id.F22,
                             CURRENCY = subCurrency.Alphabeticcode,
                             AUTH_NO = string.IsNullOrWhiteSpace(subId63_02.Value) ? "" : subId63_02.Value,
                             INVOICE = string.IsNullOrWhiteSpace(subId63_04.Value) ? "" : subId63_04.Value,
                             RESP_CODE_HOST = !string.IsNullOrWhiteSpace(id.Mti) ? (id.Mti =="0800" && id.F03== "029899" && (!string.IsNullOrWhiteSpace(subId63_05.Value) && subId63_05.Value=="001") ? "000": (string.IsNullOrWhiteSpace(subId63_05.Value) ? "": subId63_05.Value)) : "",
                             RESP_MSG_HOST = string.IsNullOrWhiteSpace(subId63_06.Value) ? "": subId63_06.Value,
                             RESP_CODE_DEV = string.IsNullOrWhiteSpace(subId63_07.Value) ? "" : subId63_07.Value,
                             RESP_MSG_DEV = !string.IsNullOrWhiteSpace(id.Mti)? (id.Mti == "0500" ? (string.IsNullOrWhiteSpace(subId63_14.Value) ? (string.IsNullOrWhiteSpace(subId63_08.Value)? subId63_06.Value:subId63_08.Value): ""):""):"",
                             TRAN_DATE = !string.IsNullOrWhiteSpace(subId63_11.Value)? subId63_11.Value :"",
                             TRAN_TIME = !string.IsNullOrWhiteSpace(subId63_12.Value) ? subId63_12.Value : "",
                             BATCH = !string.IsNullOrWhiteSpace(subId63_18.Value) ? subId63_18.Value:"",
                             TRACE = !string.IsNullOrWhiteSpace(subId63_19.Value) ? subId63_19.Value:"",
                             CARD_BRAND = !string.IsNullOrWhiteSpace(subId63_13.Value) ? subId63_13.Value:"",
                             TERMINAL_TOTALS = (!string.IsNullOrWhiteSpace(id.Mti) ? (id.Mti=="0500" ? (!string.IsNullOrWhiteSpace(subId63_15.Value)? subId63_15.Value:""):""):"").Substring(0,75).Replace('+',' '),
                             HOST_TOTALS = (!string.IsNullOrWhiteSpace(id.Mti) ? (id.Mti=="0500"? (string.IsNullOrWhiteSpace(subId63_15.Value)?"":subId63_15.Value):""):"").Substring(75,75).Replace('+',' '),
                             TIP_TOTALS = (!string.IsNullOrWhiteSpace(id.Mti) ? (id.Mti == "0500" ? (!string.IsNullOrWhiteSpace(subId63_26.Value)? subId63_26.Value : ""):""):""),
                             BATCH_TRACK_ID = (!string.IsNullOrWhiteSpace(id.Mti) ? (id.Mti == "0500" ? (!string.IsNullOrWhiteSpace(subId63_24.Value) ? subId63_24.Value : "") : id.F60):"")
                         }).Distinct().ToList();
            return result;

        }
    }
}