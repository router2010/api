
using Verisoft.EntityLibrary;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.ResponseData.Atom
{
    public class ResponseDataService : GenericRepository<Verisoft.EntityLibrary.Model.ResponseData>, IResponseDataRepository
    {
        public ResponseDataService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {

        }
    }
}