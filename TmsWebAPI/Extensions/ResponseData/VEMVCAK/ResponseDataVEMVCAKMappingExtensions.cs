using CommonTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using Verisoft.Applications.BackOffice.Extensions.ResponseData;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Extensions.ResponseData.VEMVCAK
{
    public static class ResponseDataVEMVCAKMappingExtensions
    {
        public static void AddResponseDataVEMVCAKToResponseDataRepository(IUnitOfWork unitOfWork)
        {
            var parameterTableHeader = GetParameterTableHeader();
            List<byte> dataArray = GetCAPublicKeyByteList(unitOfWork);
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
                            TableTypeId = (int)Enums.TableType.VEMVCAK,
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

        private static List<byte> GetCAPublicKeyByteList(IUnitOfWork unitOfWork)
        {
            // ASCII = Encode.GetAsciiBytes
            // Binary = (byte)
            // BCD  = Encode.Pack

            List<byte> mainDataArray = new List<byte>();

            var caPublicKeys = unitOfWork.Repository<CaPublicKeys>().FindAllBy(r => r.Status == (int)Enums.Flag.ACTIVE);

            if (caPublicKeys.Any())
            {
                foreach (var caPublicKey in caPublicKeys)
                {
                    List<byte> dataArray = new List<byte>();

                    dataArray.AddRange(Encode.HexStringToByteArray("DF8B01", false));
                    dataArray.Add((byte)Encode.HexStringToByteArray(caPublicKey.CapkRid, false).Length);
                    dataArray.AddRange(Encode.HexStringToByteArray(caPublicKey.CapkRid, false));

                    dataArray.AddRange(Encode.HexStringToByteArray("DF8B02", false));
                    dataArray.Add((byte)Encode.HexStringToByteArray(caPublicKey.CapkIndex, false).Length);
                    dataArray.AddRange(Encode.HexStringToByteArray(caPublicKey.CapkIndex, false));

                    dataArray.AddRange(Encode.HexStringToByteArray("DF8B03", false));
                    dataArray.Add((byte)Encode.HexStringToByteArray(caPublicKey.CapkAlgorithmIndicator, false).Length);
                    dataArray.AddRange(Encode.HexStringToByteArray(caPublicKey.CapkAlgorithmIndicator, false));

                    dataArray.AddRange(Encode.HexStringToByteArray("DF8B04", false));
                    dataArray.Add((byte)Encode.HexStringToByteArray(caPublicKey.CapkHashAlgorithmIndicator, false).Length);
                    dataArray.AddRange(Encode.HexStringToByteArray(caPublicKey.CapkHashAlgorithmIndicator, false));

                    dataArray.AddRange(Encode.HexStringToByteArray("DF8B05", false));
                    mainDataArray.AddRange(Encode.GetLength(Encode.HexStringToByteArray(caPublicKey.CapkModulus, false).Length));
                    #region Old Code Blog
                    //if (Encode.HexStringToByteArray(caPublicKey.CAPK_MODULUS, false).Length > 0x7F)
                    //{
                    //    if (Encode.HexStringToByteArray(caPublicKey.CAPK_MODULUS, false).Length > 0xFF)
                    //    {
                    //        dataArray.Add((byte)0x82);
                    //        dataArray.Add((byte)(Encode.HexStringToByteArray(caPublicKey.CAPK_MODULUS, false).Length / 256));
                    //        dataArray.Add((byte)(Encode.HexStringToByteArray(caPublicKey.CAPK_MODULUS, false).Length % 256));
                    //    }
                    //    else
                    //    {
                    //        dataArray.Add((byte)0x81);
                    //        dataArray.Add((byte)Encode.HexStringToByteArray(caPublicKey.CAPK_MODULUS, false).Length);
                    //    }
                    //}
                    //else
                    //    dataArray.Add((byte)Encode.HexStringToByteArray(caPublicKey.CAPK_MODULUS, false).Length);
                    #endregion
                    dataArray.AddRange(Encode.HexStringToByteArray(caPublicKey.CapkModulus, false));

                    dataArray.AddRange(Encode.HexStringToByteArray("DF8B06", false));
                    dataArray.Add((byte)Encode.HexStringToByteArray(caPublicKey.CapkExponent, false).Length);
                    dataArray.AddRange(Encode.HexStringToByteArray(caPublicKey.CapkExponent, false));

                    dataArray.AddRange(Encode.HexStringToByteArray("DF8B07", false));
                    dataArray.Add((byte)Encode.HexStringToByteArray(caPublicKey.CapkChecksum, false).Length);
                    dataArray.AddRange(Encode.HexStringToByteArray(caPublicKey.CapkChecksum, false));

                    mainDataArray.AddRange(Encode.HexStringToByteArray("BF8B01", false));
                    mainDataArray.AddRange(Encode.GetLength(dataArray.Count));

                    #region Old Code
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
                ParameterTableType = ParameterTableTypes.VEMVCAK.Value,
                Action = 0x00,
                TableNameLen = ParameterTableTypes.VEMVCAK.Name.Length,
                TableName = ParameterTableTypes.VEMVCAK.Name,
                Version = ParameterTableTypes.VEMVCAK.Version
            };
        }
    }
}