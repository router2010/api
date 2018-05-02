using System;
using System.Globalization;

namespace CommonTypes
{
    public class CommonParameter
    {
        public CommonParameter(Guid guid, int userID, int usertypeId, string userName, string name, string surname, string email)
        {
            Guid = guid;
            UserID = userID;
            UserTypeId = usertypeId;
            UserName = userName;
            Name = name;
            SurName = surname;
            Email = email;
            CurrentCultureProvider = new CultureInfo("en-US");
        }

        public Guid Guid { get; set; }
        public int UserID { get; set; }
        public int UserTypeId { get; set; }
        private IFormatProvider _currentCultureProvider;
        public string UserName { get; set; }
        public string Name { get; set; }
        public string SurName { get; set; }
        public string Email { get; set; }
        public IFormatProvider CurrentCultureProvider
        {
            get { return _currentCultureProvider; }
            set
            {
                System.Threading.Thread.CurrentThread.CurrentCulture = (CultureInfo)value;
                _currentCultureProvider = value;
            }
        }
    }
}
