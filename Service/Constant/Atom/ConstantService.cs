using CommonTypes.Page;
using System;
using System.Linq;
using Verisoft.EntityLibrary;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Constant.Atom
{
    public class ConstantService : GenericRepository<Verisoft.EntityLibrary.Model.Constant>, IConstantRepository
    {
        public ConstantService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {
        }

        public IPagedList<Verisoft.EntityLibrary.Model.Constant> GetAllConstant(int pageIndex = 0, int pageSize = Int32.MaxValue, string constantName = null, string constantDisplay = null,
            int? status = null)
        {
            var query = (from constant in Context.Constant
                         where
                             (string.IsNullOrEmpty(constantName) || constant.ConstantName == constantName) &&
                             (string.IsNullOrEmpty(constantDisplay) || constant.ConstantDisplay.Contains(constantDisplay)) &&
                             (!status.HasValue || constant.Status == status)
                         select constant).OrderBy(r => r.Displayorder);

            return new PagedList<Verisoft.EntityLibrary.Model.Constant>(query, pageIndex, pageSize);
        }
    }
}