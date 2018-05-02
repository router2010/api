using CommonTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using Verisoft.Applications.BackOffice.Extensions.ResponseData;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.EntityLibrary.Model;
using Verisoft.Modules.Services.UnitOfWork;

namespace TmsWebAPI.Extensions.ResponseData.VCOM
{
    public static class ResponseDataVCOMMappingExtensions
    {
        public static void AddResponseDataVCOMToResponseDataRepository(IUnitOfWork unitOfWork, Verisoft.EntityLibrary.Model.Terminal terminal)
        {
            var parameterTableHeader = GetParameterTableHeader();
            List<byte> dataArray = GetTerminalComminucationByteList(unitOfWork, terminal.CommunicationId);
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
                            TerminalId = terminal.TerminalId,
                            TableTypeId = (int)Enums.TableType.VCOM,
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

        private static List<byte> GetTerminalComminucationByteList(IUnitOfWork unitOfWork, int communicationId)
        {
            // ASCII = Encode.GetAsciiBytes
            // Binary = (byte)
            // BCD  = Encode.Pack

            List<byte> dataArray = new List<byte>();

            var communication = unitOfWork.Repository<Verisoft.EntityLibrary.Model.Communication>().FindFirstBy(r => r.CommunicationId == communicationId);
            if (communication != null)
            {
                dataArray.Add((byte)communication.EthernetAuthHostIp1.Length);
                dataArray.AddRange(Encode.GetAsciiBytes(communication.EthernetAuthHostIp1));
                dataArray.AddRange(Encode.Pack(communication.EthernetAuthHostPort1.GetValueOrDefault().ToString("x4")));

                dataArray.Add((byte)communication.EthernetAuthHostIp2.Length);
                dataArray.AddRange(Encode.GetAsciiBytes(communication.EthernetAuthHostIp2));
                dataArray.AddRange(Encode.Pack(communication.EthernetAuthHostPort2.GetValueOrDefault().ToString("x4")));

                dataArray.Add((byte)communication.EthernetAuthHostIp3.Length);
                dataArray.AddRange(Encode.GetAsciiBytes(communication.EthernetAuthHostIp3));
                dataArray.AddRange(Encode.Pack(communication.EthernetAuthHostPort3.GetValueOrDefault().ToString("x4")));

                dataArray.Add((byte)communication.EthernetParamHostIp1.Length);
                dataArray.AddRange(Encode.GetAsciiBytes(communication.EthernetParamHostIp1));
                dataArray.AddRange(Encode.Pack(communication.EthernetParamHostPort1.GetValueOrDefault().ToString("x4")));

                dataArray.Add((byte)communication.EthernetParamHostIp2.Length);
                dataArray.AddRange(Encode.GetAsciiBytes(communication.EthernetParamHostIp2));
                dataArray.AddRange(Encode.Pack(communication.EthernetParamHostPort2.GetValueOrDefault().ToString("x4")));

                dataArray.Add((byte)communication.EthernetParamHostIp3.Length);
                dataArray.AddRange(Encode.GetAsciiBytes(communication.EthernetParamHostIp3));
                dataArray.AddRange(Encode.Pack(communication.EthernetParamHostPort3.GetValueOrDefault().ToString("x4")));

                dataArray.Add((byte)communication.GprsApn.Length);
                dataArray.AddRange(Encode.GetAsciiBytes(communication.GprsApn));
                dataArray.Add((byte)communication.GprsLoginName.Length);
                dataArray.AddRange(Encode.GetAsciiBytes(communication.GprsLoginName));
                dataArray.Add((byte)communication.GprsLoginPass.Length);
                dataArray.AddRange(Encode.GetAsciiBytes(communication.GprsLoginPass));

                dataArray.Add((byte)communication.GprsAuthHostIp1.Length);
                dataArray.AddRange(Encode.GetAsciiBytes(communication.GprsAuthHostIp1));
                dataArray.AddRange(Encode.Pack(communication.GprsAuthHostPort1.GetValueOrDefault().ToString("x4")));

                dataArray.Add((byte)communication.GprsAuthHostIp2.Length);
                dataArray.AddRange(Encode.GetAsciiBytes(communication.GprsAuthHostIp2));
                dataArray.AddRange(Encode.Pack(communication.GprsAuthHostPort2.GetValueOrDefault().ToString("x4")));

                dataArray.Add((byte)communication.GprsAuthHostIp3.Length);
                dataArray.AddRange(Encode.GetAsciiBytes(communication.GprsAuthHostIp3));
                dataArray.AddRange(Encode.Pack(communication.GprsAuthHostPort3.GetValueOrDefault().ToString("x4")));

                dataArray.Add((byte)communication.GprsParamHostIp1.Length);
                dataArray.AddRange(Encode.GetAsciiBytes(communication.GprsParamHostIp1));
                dataArray.AddRange(Encode.Pack(communication.GprsParamHostPort1.GetValueOrDefault().ToString("x4")));

                dataArray.Add((byte)communication.GprsParamHostIp2.Length);
                dataArray.AddRange(Encode.GetAsciiBytes(communication.GprsParamHostIp2));
                dataArray.AddRange(Encode.Pack(communication.GprsParamHostPort2.GetValueOrDefault().ToString("x4")));

                dataArray.Add((byte)communication.GprsParamHostIp3.Length);
                dataArray.AddRange(Encode.GetAsciiBytes(communication.GprsParamHostIp3));
                dataArray.AddRange(Encode.Pack(communication.GprsParamHostPort3.GetValueOrDefault().ToString("x4")));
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
                ParameterTableType = ParameterTableTypes.VCOM.Value,
                Action = 0x00,
                TableNameLen = ParameterTableTypes.VCOM.Name.Length,
                TableName = ParameterTableTypes.VCOM.Name,
                Version = ParameterTableTypes.VCOM.Version
            };
        }
    }
}