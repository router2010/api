using CommonTypes.Page;
using System;
using System.Collections.Generic;
using Verisoft.Modules.Services.IsoMessage.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.IsoMessage
{
    public interface IIsoMessageRepository : IGenericRepository<Verisoft.EntityLibrary.Model.IsoMessageDetail>
    {
        List<TransactionDetailModel> GetTransactionDetails( string deviceSerialNo = null, string batchTrackId = null);
    }
}