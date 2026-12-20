using CampusFind.App_Start;
using CampusFind.Models;
using Microsoft.Owin;
using Owin;
using System.Threading.Tasks;

[assembly: OwinStartupAttribute(typeof(CampusFind.Startup))]
namespace CampusFind
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
            // Run once at startup; idempotent because Seeder checks before creating
            //Task.Run(async () =>
            //{
            //    using (var context = new ApplicationDbContext())
            //    {
            //        await IdentitySeeder.SeedAsync(context);
            //    }
            //}).GetAwaiter().GetResult();
        }
    }
}
