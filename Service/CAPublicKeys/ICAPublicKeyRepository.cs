using CommonTypes.Page;
using System;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.CAPublicKeys
{
    public interface ICAPublicKeyRepository : IGenericRepository<CaPublicKeys>
    {
        IPagedList<CaPublicKeys> GetAllCAPublicKey(int pageIndex = 0, int pageSize = Int32.MaxValue, string name = null, string rid = null, string index = null, string exponent = null, int? status = null);
    }
}