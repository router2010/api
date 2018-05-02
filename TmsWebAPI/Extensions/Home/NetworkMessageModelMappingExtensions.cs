using CommonTypes.Page;
using Verisoft.EntityLibrary;
using System.Collections.Generic;
using Verisoft.Applications.BackOffice.Extensions;
using Verisoft.Applications.BackOffice.Models.Home;
using Verisoft.EntityLibrary.Model;

namespace TmsWebAPI.Extensions.Home
{
    public static class NetworkMessageModelMappingExtensions
    {
        public static IEnumerable<NetworkMessageStaticGridModel> ToGridModel(this IPagedList<NetworkMessages> entity)
        {
            return entity.MapTo<IEnumerable<NetworkMessages>, IEnumerable<NetworkMessageStaticGridModel>>();
        }
    }
}