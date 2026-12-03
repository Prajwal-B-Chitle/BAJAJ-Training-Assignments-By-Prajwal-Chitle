using System.Web.Mvc;
using System.Web.Routing;

namespace Cartss {
    public class AreaRegistration : AreaRegistration {
        public override string AreaName {
            get {
                return "Cartss";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) {
            context.MapRoute(
                "Cartss_default",
                "Cartss/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}