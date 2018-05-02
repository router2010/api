using CommonTypes.Page;
using Verisoft.EntityLibrary;
using System;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.EmvProfile
{
    public interface IEmvProfileRepository : IGenericRepository<Verisoft.EntityLibrary.Model.EmvProfile>
    {
        IPagedList<Verisoft.EntityLibrary.Model.EmvProfile> GetAllEMVProfile(int pageIndex = 0, int pageSize = Int32.MaxValue, string name = null, int? status = null);
    }
}