using CommonTypes.Page;
using System;
using System.Collections.Generic;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.IsoMessage.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.IsoMessage
{
    public interface IIsoMessageRepository : IGenericRepository<Verisoft.EntityLibrary.Model.IsoMessageDetail>
    {
        List<TransactionDetailModel> GetTransactionDetails( string deviceSerialNo = null, string batchTrackId = null);
        List<IsoMessageFinancialModel> GetTransactionListByBatchTrackId(string batchTrackId, string F41, string F42);
    }
}