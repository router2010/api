using Verisoft.EntityLibrary;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Permission.Atom
{
    public class PermissionPropertyService : GenericRepository<PermissionProperty>, IPermissionPropertyRepository
    {
        public PermissionPropertyService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {

        }
        public StockTrackingEntities container
        {
            get { return Context as StockTrackingEntities; }
        }
    }
}