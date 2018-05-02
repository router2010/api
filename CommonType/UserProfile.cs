using CommonTypes;

namespace Verisoft.CommonModules.CommonTypes
{
    public class UserProfile
    {
        private static CommonParameter commonParameter;

        public static CommonParameter Current
        {
            get
            {
                //if (HttpContext.Current.Session["UserProfile"] == null)
                //    return null;// throw new Exception("User profile is not set");
                //return (CommonParameter)HttpContext.Current.Session["UserProfile"];

                return commonParameter;
            }
            set
            {
                commonParameter = value;

                //HttpContext.Current.Session["UserProfile"] = value;
            }
        }

        //public static void CurrentAbandon()
        //{
        //    HttpContext.Current.Session["UserProfile"] = null;
        //    HttpContext.Current.Session.Abandon();
        //}
    }
}