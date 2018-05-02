using CommonTypes.Page;
using System;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.BIN_
{
    public interface IBinRepository : IGenericRepository<Bin>
    {
        IPagedList<Bin> GetAllBin(int pageIndex = 0, int pageSize = Int32.MaxValue, int? issuerId = null, int? acquirerId = null, int? brandId = null, int? sharedBrandId = null, int? cardTypeId = null, string name = null,
            string binNumber = null, int? status = null);
    }

}