using CommonType;
using CommonTypes.Page;
using System;
using System.Collections.Generic;
using Verisoft.Applications.BackOffice.Extensions;
using Verisoft.Applications.BackOffice.Models.Merchant;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.Modules.Services.Merchant.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Extensions.Merchant
{
    public static class MerchantEditModelMappingExtensions
    {
        public static MerchantEditModel ToModel(this MerchantModel entity)
        {
            if (entity == null)
                return null;

            var model = new MerchantEditModel();
            if (entity.Merchant != null)
            {
                model.MERCHANT_ID = entity.Merchant.MerchantId;
                model.MERCHANT_CODE = entity.Merchant.MerchantCode;
                model.NAME = entity.Merchant.Name;
                model.DBA = entity.Merchant.Dba;
                model.MCG = entity.Merchant.Mcg;
                model.MCC = entity.Merchant.Mcc;
                model.SLOGAN = entity.Merchant.Slogan;
                model.MESSAGE = entity.Merchant.Message;
                model.STARTDATE = entity.Merchant.Startdate;
                model.ENDDATE = entity.Merchant.Enddate;
                model.OTHER_MESSAGE = entity.Merchant.OtherMessage;
                model.PAYMENT_DELAY_TYPE_ID = entity.Merchant.PaymentDelayTypeId;
                model.PAYMENT_TYPE_VALUE = entity.Merchant.PaymentTypeValue;
                model.ACCOUNT_NUMBER = entity.Merchant.AccountNumber;
                model.STATUS = entity.Merchant.Status;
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

        public static IEnumerable<MerchantGridModel> ToGridModel(this IPagedList<MerchantDisplayModel> entity)
        {
            return entity.MapTo<IEnumerable<MerchantDisplayModel>, IEnumerable<MerchantGridModel>>();
        }

        public static Verisoft.EntityLibrary.Model.Merchant ToEntity(this MerchantEditModel model)
        {
            var merchant = model.MapTo<MerchantEditModel, Verisoft.EntityLibrary.Model.Merchant>();
            merchant.Insertdate = DateTime.Now;
            merchant.InsertuserId = UserProfile.Current.UserID;
            return merchant;
        }

        public static Verisoft.EntityLibrary.Model.Merchant ToEntity(this MerchantEditModel model, Verisoft.EntityLibrary.Model.Merchant destination)
        {
            var merchant = model.MapTo(destination);
            merchant.Lastupdatedate = DateTime.Now;
            merchant.LastupdateuserId = UserProfile.Current.UserID;
            return merchant;
        }

        //public static void PrepareModel(this MerchantEditModel model, IUnitOfWork unitOfWork)
        //{
        //    if (model.MCG > 0)
        //        model.MCC_LIST.AddRange(SelectListHelper.GetMerchantCategoryCodeList(unitOfWork.MerchantCategoryCodeRepository, model.MCG.Value));
        //}
        // TODO:  PrepareModel metodu yapılmadı.

        public static string GenerateRandomMerchantCode(IUnitOfWork unitOfWork)
        {
            string merchantCode = Randomize.GetMerchantNo();

            var merchant = unitOfWork.Repository<Verisoft.EntityLibrary.Model.Merchant>().FindFirstBy(r => r.MerchantCode == merchantCode);
            if (merchant != null)
                GenerateRandomMerchantCode(unitOfWork);

            return merchantCode;
        }
    }
}