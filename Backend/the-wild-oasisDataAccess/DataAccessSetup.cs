using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace the_wild_oasisDataAccess
{
    public static class DataAccessSetup
    {
        //  public static ILoggerFactory LoggerFactory { get; private set; }
        //public static string ConnectionString { get; private set; }

    
           public static string ConnectionString { get; private set; }

            public static void Initialize(IConfiguration configuration)
        {

            ConnectionString = configuration.GetConnectionString("connectionString");
              
                DataAccessLogging.Initialize();
            }


        public static Serilog.ILogger GetLogger<T>() // إرجاع Serilog.ILogger
        {
            return DataAccessLogging.GetLogger<T>();
        }

    }

}