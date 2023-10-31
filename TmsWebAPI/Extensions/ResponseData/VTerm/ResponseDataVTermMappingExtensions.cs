using CommonTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using TmsWebAPI.Extensions.ResponseData.VTERM.Model;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.Modules.Services.UnitOfWork;

namespace Verisoft.Applications.BackOffice.Extensions.ResponseData.VTERM
{
    public static class ResponseDataVTermMappingExtensions
    {
        public static void AddResponseDataVTERMToResponseDataRepository(IUnitOfWork unitOfWork, Verisoft.EntityLibrary.Model.TerminalAcquirerMap terminalAcquirerMap)
        {
            var parameterTableHeader = GetParameterTableHeader();
            var vTermBase = GetVTermBase(unitOfWork, terminalAcquirerMap.TerminalId);
            var vTerms = GetVTermList(unitOfWork, terminalAcquirerMap.TerminalId, terminalAcquirerMap.TerminalAcquirerMapId);

            List<byte> dataArray = GetByteList(vTerms);
            if (dataArray != null)
            {
                parameterTableHeader.DataLen = dataArray.Count;
                List<byte> dataArrayVTermBase = GetByteListForVTermBase(parameterTableHeader, vTermBase);
                if (dataArrayVTermBase != null)
                {
                    dataArrayVTermBase.AddRange(dataArray);

                    if (dataArrayVTermBase.Count > 0)
                    {
                        #region Part version

                        //var arrayList = dataArray.Split(999); // TODO : 999 will be retrieved from webconfig file
                        //int i = 0;
                        //foreach (var data in arrayList)
                        //{
                        //    RESPONSE_DATA responseData = new RESPONSE_DATA
                        //    {
                        //        TERMINAL_ID = terminalAcquirerEditModel.TERMINAL_ID.Value,
                        //        TABLE_TYPE_ID = (int)Enums.TableType.VTERM,
                        //        PART = i,
                        //        DATA = data,
                        //        DATA_LENGHT = data.Length,
                        //        INSERTDATE = DateTime.Now,
                        //        INSERTUSER_ID = UserProfile.Current.UserID
                        //    };
                        //    i++;
                        //    unitOfWork.Repository<RESPONSE_DATA>().Add(responseData);
                        //}

                        #endregion

                        Verisoft.EntityLibrary.Model.ResponseData responseData = new Verisoft.EntityLibrary.Model.ResponseData
                        {
                            TerminalId = terminalAcquirerMap.TerminalId,
                            TableTypeId = (int)Enums.TableType.VTERM,
                            Part = 0,
                            Data = dataArrayVTermBase.ToArray(),
                            DataLenght = dataArrayVTermBase.ToArray().Length,
                            Insertdate = DateTime.Now,
                            InsertuserId = UserProfile.Current.UserID
                        };
                        unitOfWork.Repository<Verisoft.EntityLibrary.Model.ResponseData>().Add(responseData);
                    }
                }
            }
        }

        private static List<VTerm> GetVTermList(IUnitOfWork unitOfWork, int terminalId, int terminalAcquirerMapId)
        {
            var vTerms = new List<VTerm>();

            var terminalAcquirers = unitOfWork.Repository<Verisoft.EntityLibrary.Model.TerminalAcquirerMap>().FindAllBy(r => r.TerminalId == terminalId && r.Status == (int)Enums.TerminalAcquirerStatus.Active);
            if (terminalAcquirers.Any())
            {
                var constantBrandShares = unitOfWork.Repository<Verisoft.EntityLibrary.Model.Constant>().FindAllBy(r => r.ConstantName == Constant.BrandShare);
                var permissionDatas = unitOfWork.PermissionDataRepository.GetPermissionDataByObjectTypeAndObjectId(Enums.ObjectType.TerminalAcquirer, terminalAcquirerMapId);
                var acquirers = unitOfWork.AcquirerRepository.GetAcquirerInTerminalAcquirerMapByTerminalId(terminalId);
                foreach (var terminalAcquirer in terminalAcquirers)
                {
                    var vTerm = new VTerm();
                    var acquirer = acquirers.FirstOrDefault(r => r.AcquirerId == terminalAcquirer.AcquirerId);
                    if (acquirer != null)
                    {
                        vTerm.AcquirerId = acquirer.AcquirerCode;
                        vTerm.AcquirerNameLen = acquirer.Name.Length;
                        vTerm.AcquirerName = acquirer.Name;
                        vTerm.AcquirerShortNameLen = acquirer.ShortName.Length;
                        vTerm.AcquirerShortName = acquirer.ShortName;
                    }

                    var constantBrandShare = constantBrandShares.FirstOrDefault(r => r.ConstantId == terminalAcquirer.BrandShare);
                    if (constantBrandShare != null)
                    {
                        byte[] tempBrandShare = Encode.HexStr2ByteArray(constantBrandShare.ConstantValue);
                        if (tempBrandShare != null && tempBrandShare.Length > 0)
                            vTerm.BrandShare = tempBrandShare[0];
                    }

                    if (permissionDatas.Any())
                    {
                        var permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 1);
                        if (permissionData != null)
                            vTerm.Permission1 = permissionData.VALUE[0];
                        else
                            vTerm.Permission1 = 0x00;

                        permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 2);
                        if (permissionData != null)
                            vTerm.Permission2 = permissionData.VALUE[0];
                        else
                            vTerm.Permission2 = 0x00;

                        permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 3);
                        if (permissionData != null)
                            vTerm.Permission3 = permissionData.VALUE[0];
                        else
                            vTerm.Permission3 = 0x00;

                        permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 4);
                        if (permissionData != null)
                            vTerm.Permission4 = permissionData.VALUE[0];
                        else
                            vTerm.Permission4 = 0x00;

                        permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 5);
                        if (permissionData != null)
                            vTerm.Permission5 = permissionData.VALUE[0];
                        else
                            vTerm.Permission5 = 0x00;

                        permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 6);
                        if (permissionData != null)
                            vTerm.Permission6 = permissionData.VALUE[0];
                        else
                            vTerm.Permission6 = 0x00;

                        permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 7);
                        if (permissionData != null)
                            vTerm.Permission7 = permissionData.VALUE[0];
                        else
                            vTerm.Permission7 = 0x00;

                        permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 8);
                        if (permissionData != null)
                            vTerm.Permission8 = permissionData.VALUE[0];
                        else
                            vTerm.Permission8 = 0x00;

                        permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 9);
                        if (permissionData != null)
                            vTerm.Permission9 = permissionData.VALUE[0];
                        else
                            vTerm.Permission9 = 0x00;

                        permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 10);
                        if (permissionData != null)
                            vTerm.Permission10 = permissionData.VALUE[0];
                        else
                            vTerm.Permission10 = 0x00;
                    }
                    else
                    {
                        vTerm.Permission1 = 0x00;
                        vTerm.Permission2 = 0x00;
                        vTerm.Permission3 = 0x00;
                        vTerm.Permission4 = 0x00;
                        vTerm.Permission5 = 0x00;
                        vTerm.Permission6 = 0x00;
                        vTerm.Permission7 = 0x00;
                        vTerm.Permission8 = 0x00;
                        vTerm.Permission9 = 0x00;
                        vTerm.Permission10 = 0x00;
                    }

                    vTerm.AcquirerTermId = terminalAcquirer.AcquirerTerminalCode.PadRight(8, ' ');
                    vTerm.AcquirerMerchantNo = terminalAcquirer.AcquirerMerchantNo.PadRight(15, ' ');
                    vTerm.ReceiptCode = terminalAcquirer.ReceiptCode.PadRight(2, ' ');
                    vTerm.MerchantSlipNameLen = terminalAcquirer.MerchantSlipName.Length;
                    vTerm.MerchantSlipName = terminalAcquirer.MerchantSlipName;
                    vTerm.MerchantSlipAddressLen = terminalAcquirer.MerchantSlipAddress.Length;
                    vTerm.MerchantSlipAddress = terminalAcquirer.MerchantSlipAddress;
                    vTerm.MerchantCityLen = terminalAcquirer.MerchantCity.Length;
                    vTerm.MerchantCity = terminalAcquirer.MerchantCity;
                    vTerm.MerchantPhone = terminalAcquirer.MerchantPhone.PadRight(10, ' ');
                    vTerm.MCC = terminalAcquirer.Mcc.PadRight(4,' ');
                    vTerm.TCC = terminalAcquirer.Tcc.PadRight(2, ' ');
                    vTerm.TerminalSupportPhone = terminalAcquirer.TerminalSupportPhone.PadRight(10, ' ');
                    vTerm.TerminalAutorisationPhone = terminalAcquirer.TerminalAutorisationPhone.PadRight(10, ' ');
                    vTerm.SSN = terminalAcquirer.SocialSecurityNumber.PadRight(11, ' ');
                    vTerm.TaxNumber = terminalAcquirer.Taxnumber.PadRight(10, ' ');
                    vTerm.TaxOfficeLen = terminalAcquirer.Taxoffice.Length;
                    vTerm.TaxOffice = terminalAcquirer.Taxoffice;
                    vTerm.RFU = Convert.ToInt32(terminalAcquirer.Rfu);
                    vTerm.DoktorPosKdvOrani = new byte[] { 0x00, 0x00, 0x00, 0x00 };
                    vTerm.DoktorPosStopajOrani = new byte[] { 0x00, 0x00, 0x00, 0x00 };
                    vTerm.OfflineSurchargeOrani = new byte[] { 0x00, 0x00, 0x00, 0x00 };
                    vTerm.DefaultCurrency = terminalAcquirer.DefaultCurrency;
                    //vTerm.AcquirerIdTermIdExtendedData = ConfigManager.GetConfigValue<string>("VtermAcquirerTermIdExtendedDataElements");
                    // TODO: ConfigManager ??
                    vTerm.AcquirerIdTermIdExtendedDataLen = Encode.Pack(vTerm.AcquirerIdTermIdExtendedData).Count();
                    vTerm.PostCodeLen = (!string.IsNullOrWhiteSpace(terminalAcquirer.PostCode) ? terminalAcquirer.PostCode.Length : 1);
                    vTerm.PostCode = (!string.IsNullOrWhiteSpace(terminalAcquirer.PostCode) ? terminalAcquirer.PostCode : " ");
                    vTerms.Add(vTerm);
                }

                return vTerms;
            }

            return null;
        }

        private static List<byte> GetByteList(List<VTerm> vTerms)
        {
            // ASCII = Encode.GetAsciiBytes
            // Binary = (byte)
            // BCD  = Encode.Pack

            if (vTerms == null)
                return null;

            List<byte> dataArray = new List<byte>
            {
                (byte) vTerms.Count
            };

            foreach (var vTerm in vTerms)
            {
                dataArray.AddRange(Encode.Pack(vTerm.AcquirerId));
                dataArray.Add((byte)vTerm.AcquirerNameLen);
                dataArray.AddRange(Encode.GetAsciiBytes(vTerm.AcquirerName));
                dataArray.AddRange(Encode.GetAsciiBytes(vTerm.AcquirerTermId));
                dataArray.AddRange(Encode.GetAsciiBytes(vTerm.AcquirerMerchantNo));
                dataArray.Add(vTerm.BrandShare);
                dataArray.Add((byte)vTerm.AcquirerShortNameLen);
                dataArray.AddRange(Encode.GetAsciiBytes(vTerm.AcquirerShortName));
                dataArray.AddRange(Encode.GetAsciiBytes(vTerm.ReceiptCode));
                dataArray.Add((byte)vTerm.MerchantSlipNameLen);
                dataArray.AddRange(Encode.GetAsciiBytes(vTerm.MerchantSlipName));
                dataArray.Add((byte)vTerm.MerchantSlipAddressLen);
                dataArray.AddRange(Encode.GetAsciiBytes(vTerm.MerchantSlipAddress));
                dataArray.Add((byte)vTerm.MerchantCityLen);
                dataArray.AddRange(Encode.GetAsciiBytes(vTerm.MerchantCity));
                dataArray.AddRange(Encode.GetAsciiBytes(vTerm.MerchantPhone));
                dataArray.AddRange(Encode.GetAsciiBytes(vTerm.MCC));
                dataArray.AddRange(Encode.Pack(vTerm.TCC)); //
                dataArray.AddRange(Encode.GetAsciiBytes(vTerm.TerminalSupportPhone));
                dataArray.AddRange(Encode.GetAsciiBytes(vTerm.TerminalAutorisationPhone));
                dataArray.AddRange(Encode.GetAsciiBytes(vTerm.SSN));
                dataArray.AddRange(Encode.GetAsciiBytes(vTerm.TaxNumber));
                dataArray.Add((byte)vTerm.TaxOfficeLen);
                dataArray.AddRange(Encode.GetAsciiBytes(vTerm.TaxOffice));
                dataArray.Add((byte)vTerm.RFU);
                dataArray.AddRange(vTerm.DoktorPosKdvOrani);
                dataArray.AddRange(vTerm.DoktorPosStopajOrani);
                dataArray.AddRange(vTerm.OfflineSurchargeOrani);
                dataArray.AddRange(Encode.GetAsciiBytes(vTerm.DefaultCurrency));
                dataArray.Add(vTerm.Permission1);
                dataArray.Add(vTerm.Permission2);
                dataArray.Add(vTerm.Permission3);
                dataArray.Add(vTerm.Permission4);
                dataArray.Add(vTerm.Permission5);
                dataArray.Add(vTerm.Permission6);
                dataArray.Add(vTerm.Permission7);
                dataArray.Add(vTerm.Permission8);
                dataArray.Add(vTerm.Permission9);
                dataArray.Add(vTerm.Permission10);
                dataArray.AddRange(BitConverter.IsLittleEndian ? BitConverter.GetBytes((byte)vTerm.AcquirerIdTermIdExtendedDataLen).Reverse() : BitConverter.GetBytes((byte)vTerm.AcquirerIdTermIdExtendedDataLen));
                dataArray.AddRange(Encode.Pack(vTerm.AcquirerIdTermIdExtendedData));
                dataArray.Add((byte)vTerm.PostCodeLen);
                dataArray.AddRange(Encode.GetAsciiBytes(vTerm.PostCode));
            }

            return dataArray;
        }

        private static VTermBase GetVTermBase(IUnitOfWork unitOfWork, int terminalId)
        {
            var vTermBase = new VTermBase();

            var terminal = unitOfWork.Repository<Verisoft.EntityLibrary.Model.Terminal>().FindFirstBy(r => r.TerminalId == terminalId);
            if (terminal != null)
            {
                vTermBase.RFU = "3132333435363738";
                vTermBase.BatchNo = string.IsNullOrEmpty(terminal.Bat) ? "000000" : terminal.Bat.PadLeft(6, '0');
                vTermBase.Stan = string.IsNullOrEmpty(terminal.Stan) ? "000000" : terminal.Stan.PadLeft(6, '0');

                #region TAG 01

                vTermBase.GeneralExtendedData = string.Format("010002{0}{1}", terminal.MaximumNumberOfTriesSent.GetValueOrDefault().ToString().PadLeft(2, '0'), terminal.DeliveryTrialPeriod.GetValueOrDefault().ToString().PadLeft(2, '0'));

                #endregion

                #region TAG 02

                vTermBase.GeneralExtendedData += string.Format("020001{0}", terminal.SubmissionPeriod.GetValueOrDefault().ToString().PadLeft(2, '0'));

                #endregion

                #region TAG 03

                string tempDataForTag03 = string.Empty;

                tempDataForTag03 = terminal.ContactStatisticsStatus.GetValueOrDefault().ToString().PadLeft(2, '0') + terminal.MaximumContactStatisticsInformationAccumulation.GetValueOrDefault().ToString().PadLeft(4, '0');

                var permissionDatas = unitOfWork.PermissionDataRepository.GetPermissionDataByObjectTypeAndObjectId(Enums.ObjectType.Terminal, terminalId);
                if (permissionDatas.Any())
                {
                    var permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 1);
                    if (permissionData != null)
                        tempDataForTag03 += Encode.ByteArrayToHexString(permissionData.VALUE, false);
                    else
                        tempDataForTag03 += "00";

                    permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 2);
                    if (permissionData != null)
                        tempDataForTag03 += Encode.ByteArrayToHexString(permissionData.VALUE, false);
                    else
                        tempDataForTag03 += "00";

                    permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 3);
                    if (permissionData != null)
                        tempDataForTag03 += Encode.ByteArrayToHexString(permissionData.VALUE, false);
                    else
                        tempDataForTag03 += "00";

                    permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 4);
                    if (permissionData != null)
                        tempDataForTag03 += Encode.ByteArrayToHexString(permissionData.VALUE, false);
                    else
                        tempDataForTag03 += "00";
                }
                else
                    tempDataForTag03 += "00000000";

                if (!string.IsNullOrEmpty(tempDataForTag03))
                {
                    vTermBase.GeneralExtendedData += "03";
                    vTermBase.GeneralExtendedData += Encode.Pack(tempDataForTag03).Count().ToString().PadLeft(4, '0');
                    vTermBase.GeneralExtendedData += tempDataForTag03;
                }

                #endregion

                vTermBase.GeneralExtendedDataLen = Encode.Pack(vTermBase.GeneralExtendedData).Count();
            }

            return vTermBase;
        }

        private static List<byte> GetByteListForVTermBase(ParameterTableHeader parameterTableHeader, VTermBase vTermBase)
        {
            int vTermLen = 0;
            // ASCII = Encode.GetAsciiBytes
            // Binary = (byte)
            // BCD  = Encode.Pack

            if (vTermBase == null)
                return null;

            List<byte> dataArray = new List<byte>();

            dataArray.AddRange(Encode.Pack(parameterTableHeader.ParameterTableType));
            dataArray.Add(parameterTableHeader.Action);
            dataArray.AddRange(BitConverter.IsLittleEndian ? BitConverter.GetBytes((byte)parameterTableHeader.TableNameLen).Reverse() : BitConverter.GetBytes((byte)parameterTableHeader.TableNameLen));
            dataArray.AddRange(Encode.GetAsciiBytes(parameterTableHeader.TableName));
            dataArray.AddRange(Encode.Pack(parameterTableHeader.Version));
            vTermLen = 8 + 3 + 3 + 2 + vTermBase.GeneralExtendedDataLen + parameterTableHeader.DataLen;
            dataArray.AddRange(Encode.Pack(vTermLen.ToString("x8")));
            dataArray.AddRange(Encode.Pack(vTermBase.RFU));
            dataArray.AddRange(Encode.Pack(vTermBase.BatchNo));
            dataArray.AddRange(Encode.Pack(vTermBase.Stan));
            dataArray.AddRange(BitConverter.IsLittleEndian ? BitConverter.GetBytes((byte)vTermBase.GeneralExtendedDataLen).Reverse() : BitConverter.GetBytes((byte)vTermBase.GeneralExtendedDataLen));
            dataArray.AddRange(Encode.Pack(vTermBase.GeneralExtendedData));

            return dataArray;
        }

        private static ParameterTableHeader GetParameterTableHeader()
        {
            return new ParameterTableHeader
            {
                ParameterTableType = ParameterTableTypes.VTERM.Value,
                Action = 0x00,
                TableNameLen = ParameterTableTypes.VTERM.Name.Length,
                TableName = ParameterTableTypes.VTERM.Name,
                Version = ParameterTableTypes.VTERM.Version
            };
        }
    }
}