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

        public EntityLibrary.Model.Terminal GetTerminalByTerminalCodeAndSerialNoStatus(string terminalCode, string serialNo, int status)
        {
            EntityLibrary.Model.Terminal terminal = null;

            if (terminalCode == "UNKNWTID")
            {
                terminal = (from t in Context.Terminal
                            .Include(p => p.TerminalDevice)
                            join c in Context.Constant on t.Status equals c.ConstantId
                            where c.ConstantName == "FLAG"
                            && t.SerialNo == serialNo && c.ConstantValue == "S"
                            select t).FirstOrDefault();
            }
            else
            {
                if (status != (int)Enums.Flag.ACTIVE)
                {
                    terminal = Context.Terminal
                    .Include(p => p.TerminalDevice)
                    .Where(r => r.TerminalCode == terminalCode && r.SerialNo == serialNo).OrderByDescending(t => t.Insertdate).FirstOrDefault();
                }
                else
                {
                    terminal = Context.Terminal
                    .Include(p => p.TerminalDevice)
                    .Where(r => r.TerminalCode == terminalCode && r.SerialNo == serialNo && r.Status == status).FirstOrDefault();
                }
            }



            if (terminal != null)
            {
                var terminalAcquirerFirst = Context.TerminalAcquirerMap
                    .Include(p => p.Acquirer)
                    .FirstOrDefault(r => r.TerminalId == terminal.TerminalId && r.AcquirerTerminalCode == terminal.TerminalCode);

                if (terminalAcquirerFirst != null)
                    terminal.TerminalAcquirerMap.Add(terminalAcquirerFirst);
            }

            return terminal;
        }
        public EntityLibrary.Model.Terminal GetTerminalByTerminalCodeAndSerialNo(string terminalCode, string serialNo)
        {
            var terminal = Context.Terminal
                .Include(p => p.TerminalDevice)
                .Where(r => r.TerminalCode == terminalCode && r.SerialNo == serialNo && r.Status == (int)Enums.Flag.ACTIVE).FirstOrDefault();

            if (terminal != null)
            {
                var terminalAcquirerFirst = Context.TerminalAcquirerMap
                    .Include(p => p.Acquirer)
                    .FirstOrDefault(r => r.TerminalId == terminal.TerminalId && r.AcquirerTerminalCode == terminal.TerminalCode &&
                    r.Status == (int)Enums.TerminalAcquirerStatus.Active);

                if (terminalAcquirerFirst != null)
                    terminal.TerminalAcquirerMap.Add(terminalAcquirerFirst);
            }

            return terminal;
        }

        public TerminalTokenModel GetTerminalAuthentication(string terminalCode, string DeviceSerial)
        {
            return (from terminal in Context.Terminal
                    join terminalDevice in Context.TerminalDevice on terminal.TerminalId equals terminalDevice.TerminalId into cc
                    from terminalDevice in cc.DefaultIfEmpty().Where(r => r.DeviceSerialNo == DeviceSerial)
                    where terminal.TerminalCode == terminalCode &&
                    terminal.Status == (int)Enums.Flag.ACTIVE
                    select new TerminalTokenModel
                    {
                        DeviceSerialNo = terminalDevice.DeviceSerialNo,
                        TerminalCode = terminal.TerminalCode,
                        TerminalDeviceId = terminalDevice.TerminalDeviceId
                    }).FirstOrDefault();


        }
    }
}