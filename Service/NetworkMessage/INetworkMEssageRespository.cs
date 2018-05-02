using CommonTypes.Page;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.NetworkMessage
{
    public interface INetworkMessageRespository : IGenericRepository<NetworkMessages>
    {
        IPagedList<NetworkMessages> GetAllNetworkMessagess(int pageIndex = 0, int pageSize = int.MaxValue, string mti = null, string processingCode = null, string stan = null, string retRefNo = null, string terminalSerialNo = null,
                                                            string terminalCode = null, string responseCode = null);
    }
}