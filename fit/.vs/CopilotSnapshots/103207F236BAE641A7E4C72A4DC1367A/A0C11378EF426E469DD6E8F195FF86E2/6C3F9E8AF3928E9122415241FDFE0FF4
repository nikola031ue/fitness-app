using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;
using fit.Infrastructure;

namespace fit
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // CORS — allow all origins for web + mobile clients
            // Restrict AllowAnyOrigin to specific domains in production
            var cors = new EnableCorsAttribute(
                origins: "*",
                headers: "*",
                methods: "GET,POST,PUT,DELETE,OPTIONS");
            config.EnableCors(cors);

            // JSON only — removes the XML formatter so all responses are JSON
            config.Formatters.Remove(config.Formatters.XmlFormatter);
            config.Formatters.JsonFormatter.SerializerSettings.ContractResolver =
                new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver();

            // Dependency injection
            config.DependencyResolver = new SimpleDependencyResolver();

            // Attribute routing (required for [RoutePrefix] / [Route])
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
