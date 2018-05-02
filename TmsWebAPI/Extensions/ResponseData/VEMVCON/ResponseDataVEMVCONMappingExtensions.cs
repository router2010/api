using CommonTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using Verisoft.Applications.BackOffice.Extensions.ResponseData;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Extensions.ResponseData.VEMVCON
{
    public static class ResponseDataVEMVCONMappingExtensions
    {
        public static void AddResponseDataVEMVCONToResponseDataRepository(IUnitOfWork unitOfWork)
        {
            var parameterTableHeader = GetParameterTableHeader();
            List<byte> dataArray = GetEMVProfileByteList(unitOfWork);
            if (dataArray != null && dataArray.Count > 0)
            {
                parameterTableHeader.DataLen = dataArray.Count;
                List<byte> dataArrayParameterTableHeader = GetByteListForParameterTableHeader(parameterTableHeader);
                if (dataArrayParameterTableHeader != null)
                {
                    dataArrayParameterTableHeader.AddRange(dataArray);
                    if (dataArrayParameterTableHeader.Count > 0)
                    {
                        Verisoft.EntityLibrary.Model.ResponseData responseData = new Verisoft.EntityLibrary.Model.ResponseData
                        {
                            TableTypeId = (int)Enums.TableType.VEMVCON,
                            Part = 0,
                            Data = dataArrayParameterTableHeader.ToArray(),
                            DataLenght = dataArray.ToArray().Length,
                            Insertdate = DateTime.Now,
                            InsertuserId = UserProfile.Current.UserID
                        };
                        unitOfWork.Repository<Verisoft.EntityLibrary.Model.ResponseData>().Add(responseData);
                    }
                }
            }
        }

        private static List<byte> GetEMVProfileByteList(IUnitOfWork unitOfWork)
        {
            // ASCII = Encode.GetAsciiBytes
            // Binary = (byte)
            // BCD  = Encode.Pack

            List<byte> mainDataArray = new List<byte>();

            var emvProfiles = unitOfWork.Repository<Verisoft.EntityLibrary.Model.EmvProfile>().FindAllBy(r => r.Status == (int)Enums.Flag.ACTIVE);

            if (emvProfiles.Any())
            {
                foreach (var emvProfile in emvProfiles)
                {
                    List<byte> dataArray = new List<byte>();

                    dataArray.AddRange(Encode.HexStringToByteArray("9F06", false));
                    dataArray.Add((byte)Encode.Pack(emvProfile.AidTerminal).Length);
                    dataArray.AddRange(Encode.Pack(emvProfile.AidTerminal));

                    dataArray.AddRange(Encode.HexStringToByteArray("9F35", false));
                    dataArray.Add((byte)Encode.Pack(emvProfile.TerminalType).Length);
                    dataArray.AddRange(Encode.Pack(emvProfile.TerminalType));

                    dataArray.AddRange(Encode.HexStringToByteArray("9F33", false));
                    dataArray.Add((byte)Encode.HexStringToByteArray(emvProfile.TerminalCapabilities, false).Length);
                    dataArray.AddRange(Encode.HexStringToByteArray(emvProfile.TerminalCapabilities, false));

                    dataArray.AddRange(Encode.HexStringToByteArray("9F40", false));
                    dataArray.Add((byte)Encode.HexStringToByteArray(emvProfile.AdditionalTerminalCapabilities, false).Length);
                    dataArray.AddRange(Encode.HexStringToByteArray(emvProfile.AdditionalTerminalCapabilities, false));

                    dataArray.AddRange(Encode.HexStringToByteArray("9F1A", false));
                    dataArray.Add((byte)Encode.Pack(emvProfile.TerminalCountryCode).Length);
                    dataArray.AddRange(Encode.Pack(emvProfile.TerminalCountryCode));

                    dataArray.AddRange(Encode.HexStringToByteArray("5F2A", false));
                    dataArray.Add((byte)Encode.Pack(emvProfile.TransactionCurrencyCode.PadLeft(4, '0')).Length);
                    dataArray.AddRange(Encode.Pack(emvProfile.TransactionCurrencyCode.PadLeft(4, '0')));

                    dataArray.AddRange(Encode.HexStringToByteArray("5F36", false));
                    dataArray.Add((byte)Encode.Pack(emvProfile.TransactionCurrencyExponent).Length);
                    dataArray.AddRange(Encode.Pack(emvProfile.TransactionCurrencyExponent));

                    dataArray.AddRange(Encode.HexStringToByteArray("DF8B11", false));
                    dataArray.Add((byte)Encode.Pack(emvProfile.ThresholdValueForBiasedRandomSelection).Length);
                    dataArray.AddRange(Encode.Pack(emvProfile.ThresholdValueForBiasedRandomSelection));

                    dataArray.AddRange(Encode.HexStringToByteArray("DF8B12", false));
                    dataArray.Add((byte)Encode.Pack(emvProfile.Ddol).Length);
                    dataArray.AddRange(Encode.Pack(emvProfile.Ddol));

                    dataArray.AddRange(Encode.HexStringToByteArray("DF8B13", false));
                    dataArray.Add((byte)Encode.Pack(emvProfile.Tdol).Length);
                    dataArray.AddRange(Encode.Pack(emvProfile.Tdol));

                    dataArray.AddRange(Encode.HexStringToByteArray("DF8B14", false));
                    dataArray.Add((byte)Encode.Pack(emvProfile.MaxTargetPercUsedForBiasedRandomSel).Length);
                    dataArray.AddRange(Encode.Pack(emvProfile.MaxTargetPercUsedForBiasedRandomSel));

                    dataArray.AddRange(Encode.HexStringToByteArray("DF8B15", false));
                    dataArray.Add((byte)Encode.Pack(emvProfile.TargetPercUsedForRandomSelection).Length);
                    dataArray.AddRange(Encode.Pack(emvProfile.TargetPercUsedForRandomSelection));

                    dataArray.AddRange(Encode.HexStringToByteArray("DF8120", false));
                    dataArray.Add((byte)Encode.Pack(emvProfile.TacDefault).Length);
                    dataArray.AddRange(Encode.Pack(emvProfile.TacDefault));

                    dataArray.AddRange(Encode.HexStringToByteArray("DF8121", false));
                    dataArray.Add((byte)Encode.Pack(emvProfile.TacDenial).Length);
                    dataArray.AddRange(Encode.Pack(emvProfile.TacDenial));

                    dataArray.AddRange(Encode.HexStringToByteArray("DF8122", false));
                    dataArray.Add((byte)Encode.Pack(emvProfile.TacOnline).Length);
                    dataArray.AddRange(Encode.Pack(emvProfile.TacOnline));

                    dataArray.AddRange(Encode.HexStringToByteArray("9F09", false));
                    dataArray.Add((byte)Encode.Pack(emvProfile.TerminalApplicationVersionNumber).Length);
                    dataArray.AddRange(Encode.Pack(emvProfile.TerminalApplicationVersionNumber));

                    dataArray.AddRange(Encode.HexStringToByteArray("9F1B", false));
                    dataArray.Add((byte)Encode.HexStringToByteArray(int.Parse(emvProfile.EmvTerminalFloorLimit.GetValueOrDefault().ToString().Replace(".", "").Replace(",","")).ToString("x8"), false).Length);
                    dataArray.AddRange(Encode.HexStringToByteArray(int.Parse(emvProfile.EmvTerminalFloorLimit.GetValueOrDefault().ToString().Replace(".", "").Replace(",", "")).ToString("x8"), false));

                    dataArray.AddRange(Encode.HexStringToByteArray("DF8B16", false));
                    dataArray.Add((byte)Encode.Pack(emvProfile.ApplicationSelectionIndicator).Length);
                    dataArray.AddRange(Encode.Pack(emvProfile.ApplicationSelectionIndicator));

                    mainDataArray.AddRange(Encode.HexStringToByteArray("BF8B02", false));
                    mainDataArray.AddRange(Encode.GetLength(dataArray.Count));

                    #region Old Code Blog
                    //if (dataArray.Count > 0x7F)
                    //{
                    //    if (dataArray.Count > 0xFF)
                    //    {
                    //        mainDataArray.Add((byte)0x82);
                    //        mainDataArray.Add((byte)(dataArray.Count / 256));
                    //        mainDataArray.Add((byte)(dataArray.Count % 256));
                    //    }
                    //    else
                    //    {
                    //        mainDataArray.Add((byte)0x81);
                    //        mainDataArray.Add((byte)dataArray.Count);
                    //    }
                    //}
                    //else
                    //    mainDataArray.Add((byte)dataArray.Count);
                    #endregion

                    mainDataArray.AddRange(dataArray);
                }
            }

            return mainDataArray;
        }

        private static List<byte> GetByteListForParameterTableHeader(ParameterTableHeader parameterTableHeader)
        {
            // ASCII = Encode.GetAsciiBytes
            // Binary = (byte)
            // BCD  = Encode.Pack

            List<byte> dataArray = new List<byte>();

            dataArray.AddRange(Encode.Pack(parameterTableHeader.ParameterTableType));
            dataArray.Add(parameterTableHeader.Action);
            dataArray.AddRange(BitConverter.IsLittleEndian ? BitConverter.GetBytes((byte)parameterTableHeader.TableNameLen).Reverse() : BitConverter.GetBytes((byte)parameterTableHeader.TableNameLen));
            dataArray.AddRange(Encode.GetAsciiBytes(parameterTableHeader.TableName));
            dataArray.AddRange(Encode.Pack(parameterTableHeader.Version));
            dataArray.AddRange(Encode.Pack(parameterTableHeader.DataLen.ToString("x8")));

            return dataArray;
        }

        private static ParameterTableHeader GetParameterTableHeader()
        {
            return new ParameterTableHeader
            {
                ParameterTableType = ParameterTableTypes.VEMVCON.Value,
                Action = 0x00,
                TableNameLen = ParameterTableTypes.VEMVCON.Name.Length,
                TableName = ParameterTableTypes.VEMVCON.Name,
                Version = ParameterTableTypes.VEMVCON.Version
            };
        }
    }
}