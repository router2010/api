using System.Linq;
using CommonTypes.Page;
using Verisoft.EntityLibrary;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.Log.Atom
{
    public class LogService : GenericRepository<NlogHistory>, ILogRepository
    {
        public LogService(TmsContext stockTrackingEntities) : base(stockTrackingEntities)
        {

        }
        public IPagedList<NlogHistory> GetAllLog(int pageIndex = 0, int pageSize = int.MaxValue, string message = null, string level = null)
        {
            var query = (from nlogHistory in Context.NlogHistory
                         where
                             (string.IsNullOrEmpty(message) || nlogHistory.Message.Contains(message)) &&
                             (string.IsNullOrEmpty(level) || nlogHistory.Level == level)
                         select nlogHistory).OrderByDescending(r => r.NlogHistoryId);

            return new PagedList<NlogHistory>(query, pageIndex, pageSize);
        }
    }
}
