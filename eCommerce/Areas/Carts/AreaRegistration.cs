namespace Carts {
    public class AreaRegistration : AreaRegistration {
        public override string AreaName => "Carts";

        public override void RegisterArea(AreaRegistrationContext context) {
            context.MapRoute(
                name: "Carts_default",
                url: "Carts/{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}