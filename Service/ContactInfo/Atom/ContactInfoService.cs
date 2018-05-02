using Verisoft.EntityLibrary;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.Repository;

namespace Verisoft.Modules.Services.ContactInfo.Atom
{
    public class ContactInfoService : GenericRepository<Contactinfo>, IContactInfoRepository
    {
        public ContactInfoService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {

        }
    }
}