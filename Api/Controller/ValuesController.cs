using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller
{

  [Route("api/[controller]")]
  [ApiController]
  public class ValuesController : ControllerBase
  {

    private readonly IDbConnectionFactory _dbFactory;

    public ValuesController(IDbConnectionFactory dbFactory)
    {
      _dbFactory = dbFactory;
    }
    [HttpGet]
    public IActionResult Get()
    {
      return Ok(new { message = "Values from ValuesController" });
    }
    [HttpGet("checkdbconnection")]
    public IActionResult Get(int id)
    {
      return Ok(new { message = $"Value {id} from ValuesController" });
    }
  }
}
