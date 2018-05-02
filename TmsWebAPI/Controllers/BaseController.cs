using CommonTypes.PushService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
//HandleErrorAttribute reference


namespace TmsWebAPI.Controllers
{
    public class BaseController : Controller
    {
        private readonly IPushService _pushMessage = PushServiceHelper.Get();

        private string Areaname { get; set; }

        private string Controllername { get; set; }

        private string ActionName { get; set; }

        private string Actionid { get; set; }


        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            GetUrl(filterContext);
            //if (UserProfile.Current.UserID == -1)
            //{
            //    GetUrl(filterContext);
            //    filterContext.Result = new RedirectResult(string.Format("/Admin/Login?ReturnUrl={0}/{1}/{2}/{3}", Areaname, Controllername, ActionName, Actionid), false);
            //}
            base.OnActionExecuting(filterContext);
        }


        private void GetUrl(ActionExecutingContext filterContext)
        { 
            foreach (var value in filterContext.RouteData.Values)
            {
                if (value.Key == "controller")
                {
                    Controllername = value.Value.ToString();
                }
                if (value.Key == "action")
                {
                    ActionName = value.Value.ToString();
                }
                if (value.Key == "id")
                {
                    Actionid = value.Value.ToString();
                }
            }
        }
    }       
}