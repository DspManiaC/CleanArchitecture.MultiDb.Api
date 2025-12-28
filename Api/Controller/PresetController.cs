using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller
{
  [Route("api/[controller]")]
  [ApiController]
  public class PresetController : ControllerBase
  {
    private readonly IPresetRepository _presetRepository;
    public PresetController(IPresetRepository presetRepository)
    {
      _presetRepository = presetRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAPIMaster()
    {
      try
      {
        var apis =await  _presetRepository.GetAllAPIMasterAsync();
        if (apis != null)
        {
          return Ok(apis);
        }
      }
      catch (Exception ex)
      {
        return BadRequest(ex.Message);
      }
      return BadRequest();
    }
  }
}