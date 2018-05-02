using CommonType;
using CommonTypes;
using CommonTypes.Page;
using System;
using System.Collections.Generic;
using System.Linq;
using Verisoft.Applications.BackOffice.Extensions;
using Verisoft.Applications.BackOffice.Models.Terminal;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.Modules.Services.Terminal.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Extensions.Terminal
{
    public static class TerminalEditModelMappingExtensions
    {
        public static TerminalEditModel ToEditModel(this TerminalModel entity)
        {
            if (entity == null)
                return null;

            var model = new TerminalEditModel();
            if (entity.Terminal != null)
            {
                model.TERMINAL_ID = entity.Terminal.TerminalId;
                model.TERMINAL_CODE = entity.Terminal.TerminalCode;
                model.MERCHANT_ID = entity.Terminal.MerchantId;
                model.COMMUNICATION_ID = entity.Terminal.CommunicationId;
                model.MCG = entity.Terminal.Mcg;
                model.MCC = entity.Terminal.Mcc;
                model.STORE_NO = entity.Terminal.StoreNo;
                model.ECR_NO = entity.Terminal.EcrNo;
                model.SLIP_NAME = entity.Terminal.SlipName;
                model.SLOGAN = entity.Terminal.Slogan;
                model.LOGO = entity.Terminal.Logo;
                model.MESSAGE = entity.Terminal.Message;
                model.STARTDATE = entity.Terminal.Startdate;
                model.ENDDATE = entity.Terminal.Enddate;
                model.MODEL_ID = entity.Terminal.ModelId;
                model.SERIAL_NO = entity.Terminal.SerialNo;
                model.BAT = entity.Terminal.Bat;
                model.SEQ = entity.Terminal.Seq;
                model.MIN_AMOUNT = entity.Terminal.MinAmount;
                model.MAX_AMOUNT = entity.Terminal.MaxAmount;
                model.SALE = entity.Terminal.Sale;
                model.CANCEL = entity.Terminal.Cancel;
                model.RETURN = entity.Terminal.Return;
                model.ADMIN_PASSWORD = entity.Terminal.AdminPassword;
                model.PASSWORD_1 = entity.Terminal.Password1;
                model.PASSWORD_2 = entity.Terminal.Password2;
                model.PASSWORD_3 = entity.Terminal.Password3;
                model.MAX_TRANSACTION_COUNT_IN_BATCH = entity.Terminal.MaxTransactionCountInBatch;
                model.AUTOMATIC_EOD = entity.Terminal.AutomaticEod;
                model.AUTOMATIC_EOD_TIME = entity.Terminal.AutomaticEodTime;
                model.AUTO_EOD_MAX_HANDSHALE_TRY_COUNT = entity.Terminal.AutoEodMaxHandshaleTryCount;
                model.AUTO_EOD_MAX_HANDSHALE_PERIOD = entity.Terminal.AutoEodMaxHandshalePeriod;
                model.WAITING_TIME_AFTER_MANUAL_EOD = entity.Terminal.WaitingTimeAfterManualEod;
                model.TMK_ID_PREFIX = entity.Terminal.TmkIdPrefix;

                if (!string.IsNullOrEmpty(entity.Terminal.TmkIdSeq))
                    model.TMK_ID_SEQ = entity.Terminal.TmkIdSeq.TrimStart('0');

                model.STATUS = entity.Terminal.Status;

                //model.INSTALLATION_DATE = entity.Terminal.INSTALLATION_DATE;
                //model.KSN = entity.Terminal.KSN;
                //model.TPK = entity.Terminal.TPK;
                //model.TOTAL_AMOUNT = entity.Terminal.TOTAL_AMOUNT;
                //model.MONTHLY_RENT = entity.Terminal.MONTHLY_RENT;
                //model.MONTHLY_FEE = entity.Terminal.MONTHLY_FEE;
                //model.DEPOSIT = entity.Terminal.DEPOSIT;
                //model.CASHBACK = entity.Terminal.CASHBACK;
                //model.MOTO = entity.Terminal.MOTO;
                //model.AVS = entity.Terminal.AVS;
                //model.TIP = entity.Terminal.TIP;
                //model.PREAUTH = entity.Terminal.PREAUTH;
                //model.PRECOMP = entity.Terminal.PRECOMP;
                //model.DEBIT = entity.Terminal.DEBIT;
                //model.CREDIT = entity.Terminal.CREDIT;
                //model.PREPAID = entity.Terminal.PREPAID;
                //model.GIFT = entity.Terminal.GIFT;
                //model.BONUS = entity.Terminal.BONUS;
                //model.INSTALL = entity.Terminal.INSTALL;
                //model.PIN = entity.Terminal.PIN;
                //model.CLESS = entity.Terminal.CLESS;
                //model.TOPUP = entity.Terminal.TOPUP;

                //model.TIP_RANGE_1 = entity.Terminal.TIP_RANGE_1;
                //model.TIP_RANGE_2 = entity.Terminal.TIP_RANGE_2;
                //model.TIP_RANGE_3 = entity.Terminal.TIP_RANGE_3;

                //model.PAYMENT_DELAY_TYPE_ID = entity.Terminal.PAYMENT_DELAY_TYPE_ID;

                //model.PAYMENT_TYPE_VALUE = entity.Terminal.PAYMENT_TYPE_VALUE;

                //model.ACCOUNT_NUMBER = entity.Terminal.ACCOUNT_NUMBER;

                //model.MAXIMUM_NUMBER_OF_TRIES_SENT = entity.Terminal.MAXIMUM_NUMBER_OF_TRIES_SENT;
                //model.DELIVERY_TRIAL_PERIOD = entity.Terminal.DELIVERY_TRIAL_PERIOD;
                //model.SUBMISSION_PERIOD = entity.Terminal.SUBMISSION_PERIOD;
                //model.CONTACT_STATISTICS_STATUS = entity.Terminal.CONTACT_STATISTICS_STATUS;
                //model.MAXIMUM_CONTACT_STATISTICS_INFORMATION_ACCUMULATION = entity.Terminal.MAXIMUM_CONTACT_STATISTICS_INFORMATION_ACCUMULATION;
            }

            if (entity.ContactInfo != null)
            {
                model.CONTACTINFO.CONTACTINFO_ID = entity.ContactInfo.ContactinfoId;
                model.CONTACTINFO.CONTACTINFOTYPE_ID = entity.ContactInfo.ContactinfotypeId;
                model.CONTACTINFO.OBJECTTYPE_ID = entity.ContactInfo.ObjecttypeId;
                model.CONTACTINFO.OBJECT_ID = entity.ContactInfo.ObjectId;
                model.CONTACTINFO.COUNTRY = entity.ContactInfo.Country;
                model.CONTACTINFO.CITY = entity.ContactInfo.City;
                model.CONTACTINFO.STATE = entity.ContactInfo.State;
                model.CONTACTINFO.ADDRESS = entity.ContactInfo.Address;
                model.CONTACTINFO.ADDRESS2 = entity.ContactInfo.Address2;
                model.CONTACTINFO.POSTCODE = entity.ContactInfo.Postcode;
                model.CONTACTINFO.PHONE = entity.ContactInfo.Phone;
                model.CONTACTINFO.MOBILE = entity.ContactInfo.Mobile;
                model.CONTACTINFO.FAX = entity.ContactInfo.Fax;
                model.CONTACTINFO.EMAIL = entity.ContactInfo.Email;
                model.CONTACTINFO.WEB = entity.ContactInfo.Web;
                model.CONTACTINFO.TAXOFFICE = entity.ContactInfo.Taxoffice;
                model.CONTACTINFO.TAXNUMBER = entity.ContactInfo.Taxnumber;
                model.CONTACTINFO.SUFFIX = entity.ContactInfo.Suffix;
                model.CONTACTINFO.FIRSTNAME = entity.ContactInfo.Firstname;
                model.CONTACTINFO.LASTNAME = entity.ContactInfo.Lastname;
                model.CONTACTINFO.ALTERNATEEMAIL = entity.ContactInfo.Alternateemail;
                model.CONTACTINFO.ALTERNATEPHONE = entity.ContactInfo.Alternatephone;
            }
            return model;
        }

        public static IEnumerable<TerminalGridModel> ToGridModel(this IPagedList<Verisoft.EntityLibrary.Model.Terminal> entity)
        {
            return entity.MapTo<IEnumerable<Verisoft.EntityLibrary.Model.Terminal>, IEnumerable<TerminalGridModel>>();
        }

        //public static TerminalEditModel ToModel(this TERMINAL entity)
        //{
        //    return entity.MapTo<TERMINAL, TerminalEditModel>();
        //}

        public static Verisoft.EntityLibrary.Model.Terminal ToEntity(this TerminalEditModel model)
        {
            var terminal = model.MapTo<TerminalEditModel, Verisoft.EntityLibrary.Model.Terminal>();
            terminal = SetDefaultForTerminal(terminal);
            if (!string.IsNullOrEmpty(model.TMK_ID_SEQ))
                terminal.TmkIdSeq = model.TMK_ID_SEQ.PadLeft(8, '0');
            else
                terminal.TmkIdSeq = "00000000";
            terminal.Insertdate = DateTime.Now;
            terminal.InsertuserId = UserProfile.Current.UserID;
            return terminal;
        }

        public static Verisoft.EntityLibrary.Model.Terminal ToEntity(this TerminalEditModel model, Verisoft.EntityLibrary.Model.Terminal destination)
        {
            var terminal = model.MapTo(destination);
            terminal = SetDefaultForTerminal(terminal);
            if (!string.IsNullOrEmpty(model.TMK_ID_SEQ))
                terminal.TmkIdSeq = model.TMK_ID_SEQ.PadLeft(8, '0');
            else
                terminal.TmkIdSeq = "00000000";
            terminal.Lastupdatedate = DateTime.Now;
            terminal.LastupdateuserId = UserProfile.Current.UserID;
            return terminal;
        }

        public static void PrepareModel(this TerminalEditModel model, IUnitOfWork unitOfWork)
        {
            //if (model.MCG > 0)
            //    model.MCC_LIST.AddRange(SelectListHelper.GetMerchantCategoryCodeList(unitOfWork.MerchantCategoryCodeRepository, model.MCG.Value));
            // TODO: SelectListHelper classı eksik
            if (model.TERMINAL_ID > 0)
            {
                var acquirers = unitOfWork.AcquirerRepository.GetAcquirerNotInTerminalAcquirerMapByTerminalId(model.TERMINAL_ID);
                if (acquirers != null)
                    model.ISAVAIBLEACQUIRERS = !acquirers.Any();
            }
        }

        public static string GenerateRandomTerminalCode(IUnitOfWork unitOfWork)
        {
            string terminalCode = Randomize.GetTerminalNo();

            var terminal = unitOfWork.Repository< Verisoft.EntityLibrary.Model.Terminal> ().FindFirstBy(r => r.TerminalCode == terminalCode);
            if (terminal != null)
                GenerateRandomTerminalCode(unitOfWork);

            return terminalCode;
        }

        private static Verisoft.EntityLibrary.Model.Terminal SetDefaultForTerminal(Verisoft.EntityLibrary.Model.Terminal terminal)
        {
            terminal.MaximumNumberOfTriesSent = 3;
            terminal.DeliveryTrialPeriod = 3;
            terminal.SubmissionPeriod = 3;
            terminal.ContactStatisticsStatus = 3;
            terminal.MaximumContactStatisticsInformationAccumulation = 3;
            terminal.PaymentDelayTypeId = (int)Enums.PaymentDelayType.NextDay;
            terminal.Cashback = false;
            terminal.Moto = false;
            terminal.Avs = false;
            terminal.Tip = false;
            terminal.Preauth = false;
            terminal.Precomp = false;
            terminal.Debit = false;
            terminal.Credit = false;
            terminal.Prepaid = false;
            terminal.Gift = false;
            terminal.Bonus = false;
            terminal.Install = false;
            terminal.Pin = false;
            terminal.Pin = false;
            terminal.Cless = false;
            terminal.Topup = false;
            return terminal;
        }
    }
}