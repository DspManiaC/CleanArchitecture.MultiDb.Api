using Application.Interfaces;
using Dapper;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using static Domain.Enums.CommonEnums;

namespace Infrastructure.Repositories
{
  public class PresetRepository : IPresetRepository
  {
    private readonly IDbConnectionFactory _dbFactory;

    public PresetRepository(IDbConnectionFactory dbFactory)
    {
      _dbFactory = dbFactory;
    }
    public async Task<IEnumerable<APIMaster>> GetAllAPIMasterAsync()
    {
      var selectQuery= new StringBuilder("select API_Code,API_Name,APIType from presets.dbo.APImaster where isnull(FrzInd,0) =0");

      using var db = _dbFactory.CreateConnection(DatabaseName.PRESETS.ToString());
      return await db.QueryAsync<APIMaster>(selectQuery.ToString());
    }
  }
}
