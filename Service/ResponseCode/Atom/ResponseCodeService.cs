using Verisoft.EntityLibrary;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.ResponseCode.Atom
{
    public class ResponseCodeService : GenericRepository<ResponseCodes>, IResponseCodeRepository
    {
        public ResponseCodeService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {

        }
    }
}