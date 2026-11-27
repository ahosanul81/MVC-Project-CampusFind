using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(CampusFind.Startup))]
namespace CampusFind
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
