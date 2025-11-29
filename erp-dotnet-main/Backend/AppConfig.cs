using Microsoft.Extensions.Configuration;
using System.IO;

namespace ERPMono
{
    static class AppConfig
    {
        public static IConfiguration AppSetting { get; }
        static AppConfig()
        {
            AppSetting = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json")
                    .Build();
        }
    }
}