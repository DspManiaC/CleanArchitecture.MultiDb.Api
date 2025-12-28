using Application.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.Intrinsics.X86;

namespace Infrastructure.Persistence
{
  public class DbConnectionFactory : IDbConnectionFactory
  {
    private readonly IConfiguration _config;

    public DbConnectionFactory(IConfiguration config)
    {
      _config = config;
    }

    public IDbConnection CreateConnection(string dbName)
    {
      var connectionString = _config.GetConnectionString(dbName);
      var provider = _config[$"DatabaseProviders:{dbName}"];

      if (string.IsNullOrEmpty(connectionString))
        throw new ArgumentException($"Connection string '{dbName}' not found.");
     
      return provider?.ToLower() switch
      {
        "mssql" => new SqlConnection(connectionString),
        "mysql" => new MySqlConnection(connectionString),
        #region Postgrase
        //Some developers refer to the database by its short name (postgres), while others use the full name (postgresql).
        "postgres" => new NpgsqlConnection(connectionString),     // <--- Added support
        "postgresql" => new NpgsqlConnection(connectionString),    
        #endregion// <--- Alias
        _ => throw new NotSupportedException($"Provider '{provider}' not supported.")
      };
    }
  }
}
