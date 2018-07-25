using CommonTypes;
using CommonTypes.Page;
using Verisoft.EntityLibrary;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Verisoft.Modules.Services.Repository;
using Verisoft.Modules.Services.Terminal.Model;

namespace Verisoft.Modules.Services.Terminal.Atom
{
    public class TerminalService : GenericRepository<EntityLibrary.Model.Terminal>, ITerminalRepository
    {
        public TerminalService(TmsContext stockTrackingEntities) : base(stockTrackingEntities)
        {

        }

        public IPagedList<EntityLibrary.Model.Terminal> GetAllTerminal(int pageIndex = 0, int pageSize = Int32.MaxValue, string terminalCode = null, string serialNo = null, int? merchantId = null, string storeNo = null, string ecrNo = null, int? status = null)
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

            return new PagedList<EntityLibrary.Model.Terminal>(query, pageIndex, pageSize);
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

        public EntityLibrary.Model.Terminal GetTerminalByTerminalCodeAndSerialNo(string terminalCode, string serialNo)
        {
            var terminal = Context.Terminal
                .Include(p => p.TerminalDevice)
                //.Include(p => p.TerminalAcquirerMap).ThenInclude(s => s.Acquirer)
                .Where(r => r.TerminalCode == terminalCode && r.SerialNo == serialNo && r.Status == 1).FirstOrDefault();

            if (terminal != null)
            {
                var mapQuery = (from terminalAcquirer in Context.TerminalAcquirerMap
                                where terminalAcquirer.TerminalId == terminal.TerminalId && terminalAcquirer.AcquirerTerminalCode == terminalCode
                                select terminalAcquirer).OrderByDescending(r => r.TerminalAcquirerMapId);

                terminal.TerminalAcquirerMap = mapQuery.ToList();

                var acquirerQuery = (from Acquirer in Context.Acquirer
                                     where Acquirer.AcquirerId == terminal.TerminalAcquirerMap.FirstOrDefault().AcquirerId
                                     select Acquirer);

                terminal.TerminalAcquirerMap.FirstOrDefault().Acquirer = acquirerQuery.FirstOrDefault();
            }

            //else if (terminal == null)
            //    terminal = Context.Terminal
            //    .Include(p => p.TerminalAcquirerMap).ThenInclude(s => s.Acquirer)
            //    .Where(r => r.TerminalCode == terminalCode && r.SerialNo == serialNo).FirstOrDefault();
           
            return terminal;
        }
    }
}