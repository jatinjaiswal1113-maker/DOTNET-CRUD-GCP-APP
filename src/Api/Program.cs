using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace dotnet_crud_gcp_app.Api
{
    public class Program
    {
        // This is the main entry point of the application
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        // This configures the web server
        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    } // <-- The missing '}' was likely for this class definition
}
