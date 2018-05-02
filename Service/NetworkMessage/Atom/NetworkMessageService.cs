using CommonTypes.Page;
using System;
using System.Linq;
using Verisoft.EntityLibrary;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.NetworkMessage.Atom
{
    public class NetworkMessageService : GenericRepository<NetworkMessages>, INetworkMessageRespository
    {
        public NetworkMessageService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {
        }

        public IPagedList<NetworkMessages> GetAllNetworkMessagess(int pageIndex = 0, int pageSize = Int32.MaxValue, string mti = null,
            string processingCode = null, string stan = null, string retRefNo = null, string terminalSerialNo = null,
            string terminalCode = null, string responseCode = null)
        {
            var query = (from permission in Context.NetworkMessages
                         where
                    (string.IsNullOrEmpty(mti) || permission.Mti.Contains(mti)) &&
                    (string.IsNullOrEmpty(processingCode) || permission.ProcessingCode.Contains(processingCode)) &&
                    (string.IsNullOrEmpty(stan) || permission.Stan.Contains(stan)) &&
                    (string.IsNullOrEmpty(retRefNo) || permission.RetRefno.Contains(retRefNo)) &&
                    (string.IsNullOrEmpty(terminalSerialNo) || permission.TerminalSerialNo == terminalSerialNo) &&
                    (string.IsNullOrEmpty(terminalCode) || permission.TerminalCode == terminalCode) &&
                    (string.IsNullOrEmpty(responseCode) || permission.ResponseCode == responseCode)
                         select permission).OrderByDescending(r => r.NetworkMessagesId);

            return new PagedList<NetworkMessages>(query, pageIndex, pageSize);
        }
    }
}