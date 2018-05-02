using CommonTypes.Page;
using System;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Issuer
{
    public interface IIssuerRepository : IGenericRepository<Verisoft.EntityLibrary.Model.Issuer>
    {
        IPagedList<Verisoft.EntityLibrary.Model.Issuer> GetAllIssuer(int pageIndex = 0, int pageSize = Int32.MaxValue, string name = null, string displayName = null, string shortName = null, string issuerCode = null, int? status = null);
    }
}