using Microsoft.Extensions.Configuration;
using Serilog;

using System.IO;


namespace the_wild_oasisDataAccess
{
    public static class DataAccessLogging
    {
      
        private static bool _isInitialized = false;



        public static void Initialize()
        {
            if (!_isInitialized)
            {
           
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                    .Build();

                Log.Logger = new LoggerConfiguration()
                    .ReadFrom.Configuration(configuration)
                    .Enrich.FromLogContext() 
                    .CreateLogger();

                _isInitialized = true;
            }
        }

        public static Serilog.ILogger GetLogger<T>()
        {
            if (!_isInitialized)
            {
                Initialize();
            }
            
            return Log.ForContext<T>();
        }
    }

}
