using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Application.Interfaces
{
  public interface IDbConnectionFactory
  {
    /// <summary>
    /// Creates a connection based on the database name (e.g., "sales97", "fit")
    /// defined in appsettings.json.
    /// </summary>
    IDbConnection CreateConnection(string dbName);
  }
}
