using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(IP_Web.Startup))]
namespace IP_Web
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
