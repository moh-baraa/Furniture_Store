using Furniture_Store.Core.Common;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace Furniture_Store.Infra.Common
{
    public class DbContext : IDbContext
    {
        private DbConnection connection;
        private readonly IConfiguration configuration;
        public DbContext(IConfiguration _configuration)
        {
            configuration = _configuration;
        }
        public DbConnection Connection 
        {
            get 
            {
                if (connection == null)
                {
                    connection = new OracleConnection(configuration["ConnectionStrings:DBConnectionString"]);
                    connection.Open();
                } else if(connection.State != System.Data.ConnectionState.Open)
                {
                    connection.Open();
                }
                return connection; 
            } 
        }
    }
}
