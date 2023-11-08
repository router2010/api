using CommonTypes.Page;
using System.Collections.Generic;
using TmsWebAPI.Models.Log;
using Verisoft.Applications.BackOffice.Extensions;
using Verisoft.EntityLibrary.Model;

namespace TmsWebAPI.Extensions.Log
{
    public static class LogGridModelMappingExtensions
    {
        public static IEnumerable<LogGridModel> ToGridModel(this IPagedList<NlogHistory> entity)
        {
            return entity.MapTo<IEnumerable<NlogHistory>, IEnumerable<LogGridModel>>();
        }
    }
}
