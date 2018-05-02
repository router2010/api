namespace Verisoft.Applications.BackOffice.Extensions.ResponseData
{
    public class ParameterTableHeader
    {
        public string ParameterTableType { get; set; }
        public byte Action { get; set; }
        public int TableNameLen { get; set; }
        public string TableName { get; set; }
        public string Version { get; set; }
        public int DataLen { get; set; }
    }
}