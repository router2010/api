using CommonTypes;
using System.Collections.Generic;
using System.Linq;
using Verisoft.Modules.Services.UnitOfWork;

namespace Verisoft.Applications.BackOffice.Extensions.ResponseData
{
    public static class ResponseDataMappingExtensions
    {
        public static void DeleteResponseDataToResponseDataRepository(IUnitOfWork unitOfWork, Enums.TableType tableType, int? terminalId = null)
        {
            List<Verisoft.EntityLibrary.Model.ResponseData> responseDatas;

            if (tableType != Enums.TableType.VBIN && tableType != Enums.TableType.VEMVCON && tableType != Enums.TableType.VEMVCAK) // VBIN & VEMVCON & VEMVCAK is sending whole terminals in the database
                responseDatas = unitOfWork.Repository<Verisoft.EntityLibrary.Model.ResponseData>().FindAllBy(r => r.TableTypeId == (int)tableType && r.TerminalId == terminalId);
            else
                responseDatas = unitOfWork.Repository<Verisoft.EntityLibrary.Model.ResponseData>().FindAllBy(r => r.TableTypeId == (int)tableType);

            if (responseDatas.Any())
            {
                foreach (var responseData in responseDatas)
                {
                    unitOfWork.Repository<Verisoft.EntityLibrary.Model.ResponseData>().Delete(responseData);
                }
            }
        }
    }
}