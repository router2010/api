using CommonTypes.Page;
using Verisoft.Modules.Services.Repository;
using Verisoft.Modules.Services.Terminal.Model;

namespace Verisoft.Modules.Services.Terminal
{
    public interface ITerminalRepository : IGenericRepository<EntityLibrary.Model.Terminal>
    {
        IPagedList<EntityLibrary.Model.Terminal> GetAllTerminal(int pageIndex = 0, int pageSize = int.MaxValue, string terminalCode = null, string serialNo = null, int? merchantId = null,
           string storeNo = null, string ecrNo = null, int? status = null);

        TerminalModel GetTerminalModelByTerminalId(int terminalId);

        TerminalMerchantModel GetTerminalMerchantModelByTerminalId(int terminalId);

        EntityLibrary.Model.Terminal GetTerminalByTerminalCodeAndSerialNo(string terminalCode, string serialNo);

        EntityLibrary.Model.Terminal GetTerminalByTerminalCodeAndSerialNoStatus(string terminalCode, string serialNo, int status);

        TerminalTokenModel GetTerminalAuthentication(string terminalCode, string DeviceSerial);
    }
}