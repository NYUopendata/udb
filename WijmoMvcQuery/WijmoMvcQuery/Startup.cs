using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(WijmoMvcQuery.Startup))]

namespace WijmoMvcQuery
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}