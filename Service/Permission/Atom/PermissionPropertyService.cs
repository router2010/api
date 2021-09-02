using Verisoft.EntityLibrary;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Permission.Atom
{
    public class PermissionPropertyService : GenericRepository<PermissionProperty>, IPermissionPropertyRepository
    {
        public PermissionPropertyService(TmsContext stockTrackingEntities) : base(stockTrackingEntities)
        {

        }
        public TmsContext container
        {
            get { return Context as TmsContext; }
        }
    }
}