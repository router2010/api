using System;
using System.Linq;
using Verisoft.EntityLibrary;
using Verisoft.Modules.Services.Repository;
using CommonTypes.Page;

namespace Verisoft.Modules.Services.User.Atom
{
    public class UserService : GenericRepository<Verisoft.EntityLibrary.Model.User>, IUserRepository
    {
        public UserService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {

        }

        public IPagedList<Verisoft.EntityLibrary.Model.User> GetAllUser(int pageIndex = 0, int pageSize = Int32.MaxValue, string name = null, string surname = null,
            string username = null, string email = null, int? userTypeId = null, int? status = null)
        {
            var query = (from user in Context.User
                         where
                             (string.IsNullOrEmpty(name) || user.Name.Contains(name)) &&
                             (string.IsNullOrEmpty(surname) || user.Surname.Contains(surname)) &&
                             (string.IsNullOrEmpty(username) || user.Username.Contains(username)) &&
                             (string.IsNullOrEmpty(email) || user.Email.Contains(email)) &&
                             (!userTypeId.HasValue || user.UsertypeId == userTypeId) &&
                             (!status.HasValue || user.Status == status)
                         select user).OrderByDescending(r => r.UserId);
              
            return new PagedList<Verisoft.EntityLibrary.Model.User>(query, pageIndex, pageSize);
        }
    }
}