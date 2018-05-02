using CommonTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using Verisoft.Applications.BackOffice.Extensions.ResponseData;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Extensions.ResponseData.VEOD
{
    public static class ResponseDataVEODMappingExtensions
    {
        public static void AddResponseDataVEODToResponseDataRepository(IUnitOfWork unitOfWork, Verisoft.EntityLibrary.Model.Terminal terminal)
        {
            var parameterTableHeader = GetParameterTableHeader();

            List<byte> dataArray = GetByteList(terminal);
            if (dataArray != null)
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
                            TerminalId = terminal.TerminalId,
                            TableTypeId = (int)Enums.TableType.VEOD,
                            Part = 0,
                            Data = dataArrayParameterTableHeader.ToArray(),
                            DataLenght = dataArray.ToArray().Length,
                            Insertdate = DateTime.Now,
                            InsertuserId = UserProfile.Current.UserID
                        };
                        unitOfWork.Repository< Verisoft.EntityLibrary.Model.ResponseData> ().Add(responseData);
                    }
                }
            }
        }

        private static List<byte> GetByteList(Verisoft.EntityLibrary.Model.Terminal model)
        {
            // ASCII = Encode.GetAsciiBytes
            // Binary = (byte)
            // BCD  = Encode.Pack

            if (model == null)
                return null;

            List<byte> dataArray = new List<byte>();

            dataArray.AddRange(Encode.Pack(model.MaxTransactionCountInBatch.GetValueOrDefault().ToString().PadLeft(4, '0')));
            dataArray.Add(model.AutomaticEod ? (byte)1 : (byte)0);
            dataArray.AddRange(Encode.Pack(model.AutomaticEodTime.GetValueOrDefault().ToString("hhmm").PadLeft(4, '0')));
            dataArray.Add((byte)model.AutoEodMaxHandshaleTryCount.GetValueOrDefault());
            dataArray.Add((byte)model.AutoEodMaxHandshalePeriod.GetValueOrDefault());
            dataArray.Add((byte)model.WaitingTimeAfterManualEod.GetValueOrDefault());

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
                ParameterTableType = ParameterTableTypes.VEOD.Value,
                Action = 0x00,
                TableNameLen = ParameterTableTypes.VEOD.Name.Length,
                TableName = ParameterTableTypes.VEOD.Name,
                Version = ParameterTableTypes.VEOD.Version
            };
        }
    }
}