using CommonTypes;
using Verisoft.Modules.Services.Commission.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Commission
{
    public interface ICommissionRepository : IGenericRepository<Verisoft.EntityLibrary.Model.Commission>
    {
        CommissionModel GetCommissionModelByObjectTypeIdAndObjectId(Enums.ObjectType objectType, int objectId);
    }
}