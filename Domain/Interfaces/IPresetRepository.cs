using Domain.Entities;

namespace Domain.Interfaces;

public interface IPresetRepository
{
  Task<IEnumerable<APIMaster>> GetAllAPIMasterAsync();
}