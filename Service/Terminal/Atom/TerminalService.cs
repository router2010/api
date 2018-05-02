using CommonTypes;
using CommonTypes.Page;
using Verisoft.EntityLibrary;
using System;
using System.Linq;
using Verisoft.Modules.Services.Repository;
using Verisoft.Modules.Services.Terminal.Model;

namespace Verisoft.Modules.Services.Terminal.Atom
{
    public class TerminalService : GenericRepository<Verisoft.EntityLibrary.Model.Terminal>, ITerminalRepository
    {
        public TerminalService(StockTrackingEntities stockTrackingEntities) : base(stockTrackingEntities)
        {

        }

        public IPagedList<Verisoft.EntityLibrary.Model.Terminal> GetAllTerminal(int pageIndex = 0, int pageSize = Int32.MaxValue, string terminalCode = null, string serialNo = null, int? merchantId = null, string storeNo = null, string ecrNo = null, int? status = null)
        {
            var query = (from terminal in Context.Terminal
                         where
                             (string.IsNullOrEmpty(terminalCode) || terminal.TerminalCode == terminalCode) &&
                             (string.IsNullOrEmpty(serialNo) || terminal.SerialNo == serialNo) &&
                             (string.IsNullOrEmpty(storeNo) || terminal.StoreNo == storeNo) &&
                             (string.IsNullOrEmpty(ecrNo) || terminal.EcrNo == ecrNo) &&
                             (!merchantId.HasValue || terminal.MerchantId == merchantId) &&
                             (!status.HasValue || terminal.Status == status)
                         select terminal).OrderByDescending(r => r.TerminalId);

            return new PagedList<Verisoft.EntityLibrary.Model.Terminal>(query, pageIndex, pageSize);
        }

        public TerminalMerchantModel GetTerminalMerchantModelByTerminalId(int terminalId)
        {
            return (from terminal in Context.Terminal
                    join terminalContactinfo in Context.Contactinfo on terminal.TerminalId equals terminalContactinfo.ObjectId into c
                    from terminalContactinfo in c.DefaultIfEmpty().Where(r => r.ObjecttypeId == (int)Enums.ObjectType.Terminal)
                    join merchant in Context.Merchant on terminal.MerchantId equals merchant.MerchantId
                    join merchantContactinfo in Context.Contactinfo on merchant.MerchantId equals merchantContactinfo.ObjectId into cc
                    from merchantContactinfo in cc.DefaultIfEmpty().Where(r => r.ObjecttypeId == (int)Enums.ObjectType.Merchant)
                    where terminal.TerminalId == terminalId
                    select new TerminalMerchantModel
                    {
                        Terminal = terminal,
                        TerminalContactInfo = terminalContactinfo,
                        Merchant = merchant,
                        MerchantContactInfo = merchantContactinfo
                    }).FirstOrDefault();
        }

        public TerminalModel GetTerminalModelByTerminalId(int terminalId)
        {
            return (from terminal in Context.Terminal
                    join contactinfo in Context.Contactinfo on terminal.TerminalId equals contactinfo.ObjectId into c
                    from contactinfo in c.DefaultIfEmpty().Where(r => r.ObjecttypeId == (int)Enums.ObjectType.Terminal)
                    where terminal.TerminalId == terminalId
                    select new TerminalModel
                    {
                        Terminal = terminal,
                        ContactInfo = contactinfo
                    }).FirstOrDefault();
        }
    }
}