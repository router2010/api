using CommonTypes.Page;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using Verisoft.Applications.BackOffice.Models.TerminalAcquirer;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.Modules.Services.UnitOfWork;

namespace Verisoft.Applications.BackOffice.Extensions.TerminalAcquirerMap
{
    public static class TerminalAcquirerEditModelMappingExtensions
    {
        public static IEnumerable<TerminalAcquirerGridModel> ToGridModel(this IPagedList<Verisoft.EntityLibrary.Model.TerminalAcquirerMap> entity)
        {
            return entity.MapTo<IEnumerable<Verisoft.EntityLibrary.Model.TerminalAcquirerMap>, IEnumerable<TerminalAcquirerGridModel>>();
        }

        public static TerminalAcquirerEditModel ToModel(this Verisoft.EntityLibrary.Model.TerminalAcquirerMap entity)
        {
            return entity.MapTo<Verisoft.EntityLibrary.Model.TerminalAcquirerMap, TerminalAcquirerEditModel>();
        }

        public static Verisoft.EntityLibrary.Model.TerminalAcquirerMap ToEntity(this TerminalAcquirerEditModel model)
        {
            var terminalAcquirerMap = model.MapTo<TerminalAcquirerEditModel, Verisoft.EntityLibrary.Model.TerminalAcquirerMap>();
            terminalAcquirerMap.Insertdate = DateTime.Now;
            terminalAcquirerMap.InsertuserId = UserProfile.Current.UserID;
            return terminalAcquirerMap;
        }

        public static Verisoft.EntityLibrary.Model.TerminalAcquirerMap ToEntity(this TerminalAcquirerEditModel model, Verisoft.EntityLibrary.Model.TerminalAcquirerMap destination)
        {
            var terminalAcquirerMap = model.MapTo(destination);
            terminalAcquirerMap.Rfu = "0";
            terminalAcquirerMap.DoktorPosKdvOrani = 0;
            terminalAcquirerMap.DoktorPosStopajOrani = 0;
            terminalAcquirerMap.OfflineSurchargeOrani = 0;
            terminalAcquirerMap.Lastupdatedate = DateTime.Now;
            terminalAcquirerMap.LastupdateuserId = UserProfile.Current.UserID;
            return terminalAcquirerMap;
        }

        public static void PrepareModel(this TerminalAcquirerEditModel model, IUnitOfWork unitOfWork, int terminalId)
        {
            var terminalMerchantModel = unitOfWork.TerminalRepository.GetTerminalMerchantModelByTerminalId(terminalId);

            if (terminalMerchantModel == null)
                return;

            model.TERMINAL_ID = terminalMerchantModel.Terminal.TerminalId;

            if (!model.MCG.HasValue)
                model.MCG = terminalMerchantModel.Merchant.Mcg;

            if(string.IsNullOrEmpty(model.MCC))
                model.MCC = terminalMerchantModel.Merchant.Mcc;

            if (string.IsNullOrEmpty(model.ACQUIRER_MERCHANT_NO))
                model.ACQUIRER_MERCHANT_NO = terminalMerchantModel.Merchant.MerchantCode;

            if (string.IsNullOrEmpty(model.MERCHANT_SLIP_NAME))
                model.MERCHANT_SLIP_NAME = terminalMerchantModel.Terminal.SlipName;

            if (string.IsNullOrEmpty(model.MERCHANT_SLIP_ADDRESS))
                model.MERCHANT_SLIP_ADDRESS = terminalMerchantModel.MerchantContactInfo.Address != string.Empty ? terminalMerchantModel.MerchantContactInfo.Address : terminalMerchantModel.TerminalContactInfo.Address;

            if (string.IsNullOrEmpty(model.MERCHANT_CITY))
                model.MERCHANT_CITY = terminalMerchantModel.MerchantContactInfo.City != string.Empty ? terminalMerchantModel.MerchantContactInfo.City : terminalMerchantModel.TerminalContactInfo.City;

            if (string.IsNullOrEmpty(model.MERCHANT_PHONE))
                model.MERCHANT_PHONE = terminalMerchantModel.MerchantContactInfo.Phone != string.Empty ? terminalMerchantModel.MerchantContactInfo.Phone : terminalMerchantModel.TerminalContactInfo.Phone;

            if (string.IsNullOrEmpty(model.TERMINAL_SUPPORT_PHONE))
                model.TERMINAL_SUPPORT_PHONE = terminalMerchantModel.MerchantContactInfo.Phone != string.Empty ? terminalMerchantModel.MerchantContactInfo.Phone : terminalMerchantModel.TerminalContactInfo.Phone;

            if (string.IsNullOrEmpty(model.TERMINAL_AUTORISATION_PHONE))
                model.TERMINAL_AUTORISATION_PHONE = terminalMerchantModel.MerchantContactInfo.Phone != string.Empty ? terminalMerchantModel.MerchantContactInfo.Phone : terminalMerchantModel.TerminalContactInfo.Phone;

            if (string.IsNullOrEmpty(model.TAXOFFICE))
                model.TAXOFFICE = terminalMerchantModel.MerchantContactInfo.Taxoffice != string.Empty ? terminalMerchantModel.MerchantContactInfo.Taxoffice : terminalMerchantModel.TerminalContactInfo.Taxoffice;

            if (string.IsNullOrEmpty(model.TAXOFFICE))
                model.TAXOFFICE = terminalMerchantModel.MerchantContactInfo.Taxnumber != string.Empty ? terminalMerchantModel.MerchantContactInfo.Taxnumber : terminalMerchantModel.TerminalContactInfo.Taxnumber;

            //if (model.MCG > 0)
              //  model.MCC_LIST.AddRange(SelectListHelper.GetMerchantCategoryCodeList(unitOfWork.MerchantCategoryCodeRepository, model.MCG.Value));
              // TODO: SelectListHelper classı eksik.
            
            var acquirers = unitOfWork.AcquirerRepository.GetAcquirerNotInTerminalAcquirerMapByTerminalId(terminalId, model.TERMINAL_ACQUIRER_MAP_ID);
            if (acquirers != null && acquirers.Any())
            {
                model.ACQUIRER_LIST.Insert(0, new SelectListItem
                {
                    Text = "",
                    Value = string.Empty
                });

                foreach (var acquirer in acquirers.OrderBy(r => r.AcquirerCode))
                {
                    model.ACQUIRER_LIST.Add(new SelectListItem
                    {
                        Text = string.Format("{0} - {1}", acquirer.AcquirerCode, acquirer.Name),
                        Value = acquirer.AcquirerId.ToString()
                    });
                }
            }
        }
    }
}