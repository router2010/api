using System.Collections.Generic;
using System.Linq;
using Verisoft.EntityLibrary;
using Verisoft.Modules.Services.IsoMessage.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.IsoMessage.Atom
{
    public class IsoMessageService : GenericRepository<Verisoft.EntityLibrary.Model.IsoMessageDetail>, IIsoMessageRepository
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
                             PROC_CODE = isoMessageDetail.F03.Substring(1, 4) + "00",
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
            
            /*
                        var query = (from isoMessageDetail in Context.IsoMessageDetail
                                     join txnName in Context.IsoMessageF63Detail on isoMessageDetail.IsoMessageId equals txnName.IsoMessageId where txnName.Tag == "01"
                                     join authNo in Context.IsoMessageF63Detail on isoMessageDetail.IsoMessageId equals authNo.IsoMessageId where authNo.Tag == "02"
                                     join tranDate in Context.IsoMessageF63Detail on isoMessageDetail.IsoMessageId equals tranDate.IsoMessageId where tranDate.Tag == "11"
                                     join tranTime in Context.IsoMessageF63Detail on isoMessageDetail.IsoMessageId equals tranTime.IsoMessageId where tranTime.Tag == "12"

                                     join currency in Context.Currency on isoMessageDetail.F49 equals currency.Numericcode
                                     from constant in Context.Constant
                                     where(
                                           constant.ConstantName == "PROC_CODE" && constant.ConstantValue == isoMessageDetail.F03 &&
                                           isoMessageDetail.F39 == "00" &&
                                           isoMessageDetail.F60 == batchTrackId &&
                                           isoMessageDetail.F42 == deviceSerialNo &&
                                           isoMessageDetail.Mti != "0400"
                                      )

                                     select new TransactionDetailModel
                                     {
                                         AMOUNT = isoMessageDetail.F04,
                                         AUTH_NO = authNo.Value,
                                         CARD_NO = isoMessageDetail.F02,
                                         TRAN_DATE = tranDate.Value,
                                         TRAN_TIME = tranTime.Value,
                                         CURRENCY = currency.Alphabeticcode,
                                         TXN_TYPE = string.IsNullOrEmpty(txnName.Value)? constant.ConstantDisplay : txnName.Value

                                     }).Distinct().OrderByDescending(r=>r.CONVERTED_DATETIME).ToList();
            */
            return query;
        }
    
    }
}