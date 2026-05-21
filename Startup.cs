using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(GraduateJobApp.Startup))]
namespace GraduateJobApp
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
