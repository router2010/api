using CommonTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using Verisoft.Applications.BackOffice.Extensions.ResponseData;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Extensions.ResponseData.VBIN
{
    public static class ResponseDataVBINMappingExtensions
    {
        public static void AddResponseDataVBINToResponseDataRepository(IUnitOfWork unitOfWork)
        {
            var parameterTableHeader = GetParameterTableHeader();
            List<byte> dataArray = GetBINByteList(unitOfWork);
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
                            TableTypeId = (int)Enums.TableType.VBIN,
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

        private static List<byte> GetBINByteList(IUnitOfWork unitOfWork)
        {
            // ASCII = Encode.GetAsciiBytes
            // Binary = (byte)
            // BCD  = Encode.Pack

            List<byte> dataArray = new List<byte>();

            var bins = unitOfWork.Repository<Bin>().FindAllBy(r => r.Status == (int)Enums.Flag.ACTIVE);

            bins = bins.OrderBy(r => r.BinNumber).ToList();

            if (bins.Any())
            {
                var permissionDatas = unitOfWork.PermissionDataRepository.GetPermissionDataByObjectType(Enums.ObjectType.BIN);

                dataArray.Add(0); // Format Tipi Binary 0: Tam Liste 1: Fark Kayıtları
                dataArray.AddRange(Encode.Pack(bins.Count.ToString("x4"))); // Yeni Kayıt Sayısı 2 Binary Maksimum: 2048

                foreach (var bin in bins)
                {
                    dataArray.AddRange(Encode.Pack(bin.BinNumber));
                    dataArray.AddRange(Encode.GetAsciiBytes(bin.StatusNavigation.ConstantValue)); //constant->StatusNavigation
                    dataArray.AddRange(Encode.Pack(int.Parse(bin.Issuer.IssuerCode).ToString("x4")));
                    dataArray.AddRange(Encode.Pack(int.Parse(bin.Acquirer.AcquirerCode).ToString("x4")));
                    dataArray.Add((byte)bin.BrandShare.GetValueOrDefault());
                    dataArray.AddRange(Encode.GetAsciiBytes(bin.StatusNavigation.ConstantValue)); //cpnstant2_> StatusNavigation

                    if (permissionDatas.Any())
                    {
                        var currentBinPermissionDatas = permissionDatas.Where(r => r.OBJECT_ID == bin.BinId);
                        if (currentBinPermissionDatas.Any())
                        {
                            var permissionData = currentBinPermissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 1);
                            if (permissionData != null)
                                dataArray.Add(permissionData.VALUE[0]);
                            else
                                dataArray.Add(0x00);

                            permissionData = currentBinPermissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 2);
                            if (permissionData != null)
                                dataArray.Add(permissionData.VALUE[0]);
                            else
                                dataArray.Add(0x00);
                        }
                        else
                            dataArray.AddRange(new byte[] { 0x00, 0x00 });
                    }
                    else
                        dataArray.AddRange(new byte[] { 0x00, 0x00 });
                }
            }

            return dataArray;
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
                ParameterTableType = ParameterTableTypes.VBIN.Value,
                Action = 0x00,
                TableNameLen = ParameterTableTypes.VBIN.Name.Length,
                TableName = ParameterTableTypes.VBIN.Name,
                Version = ParameterTableTypes.VBIN.Version
            };
        }
    }
}