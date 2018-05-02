using CommonTypes.Page;
using Verisoft.EntityLibrary;
using System;
using System.Linq;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Communication.Atom
{
    public class CommunicationService : GenericRepository<Verisoft.EntityLibrary.Model.Communication>, ICommunicationRepository
    {
        public CommunicationService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {
        }

        public IPagedList<Verisoft.EntityLibrary.Model.Communication> GetAllCommunication(int pageIndex = 0, int pageSize = Int32.MaxValue, string name = null, int? status = null)
        {
            var query = (from communication in Context.Communication
                         where
                             (string.IsNullOrEmpty(name) || communication.Name.Contains(name)) &&
                             (!status.HasValue || communication.Status == status)
                         select communication).OrderByDescending(r => r.CommunicationId);

            return new PagedList<Verisoft.EntityLibrary.Model.Communication>(query, pageIndex, pageSize);
        }
    }
}