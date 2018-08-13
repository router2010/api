namespace Verisoft.Applications.BackOffice.Models
{
    public class DataSourceRequest
    {
        public int Page { get; set; }

        public int PageSize { get; set; }

        public DataSourceRequest()
        {
            this.Page = 1;
            this.PageSize = 20; // Default value for page.
        }
    }
}