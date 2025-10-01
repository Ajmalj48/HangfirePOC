using Hangfire;
using Hangfire.Console;
using Hangfire.SqlServer;
using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(HangfirePOC.Startup))]

namespace HangfirePOC
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // Configure Hangfire with SQL Server
            GlobalConfiguration.Configuration
                .UseSqlServerStorage("Server=STXLAPTOP103;Database=HangfireDB;Trusted_Connection=True;")
                .UseConsole();

            // Start Hangfire background processing
            app.UseHangfireServer();

            // Hangfire Dashboard (localhost:xxxx/hangfire)
            app.UseHangfireDashboard();
        }
    }
}
